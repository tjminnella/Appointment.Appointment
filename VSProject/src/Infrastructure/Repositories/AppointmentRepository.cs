using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Commands.CreateAppointment;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Domain.ValueObjects;
using WorkCare.Appointment.Infrastructure.Data;
using WorkCare.Appointment.Infrastructure.Model;
using WorkCare.Appointment.Infrastructure.Mappers;
using WorkCare.Appointment.Infrastructure.Services;
using WorkCare.Appointment.Infrastructure.Model.AppointmentDocument;
//using WorkCare.KinesisDataStream.EventLibrary;
/*using Microsoft.Extensions.Logging.Abstractions;
using Amazon.Runtime.Internal;
using System.Web;
using System.Xml.Linq;
using Microsoft.VisualBasic;
using Org.BouncyCastle.Utilities;*/

namespace WorkCare.Appointment.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly ILogger<AppointmentRepository> _logger;
    private readonly IIdentificationService _identificationService;
    private readonly CreateAppointmentCommand _command;
    private readonly AppointmentDB _db;
    private readonly IJsonService _jsonService;
    //private readonly IKinesisDataStreamEventService _eventService;

    public AppointmentRepository(ILogger<AppointmentRepository> logger, AppointmentDB appointmentDB
                , IIdentificationService identificationService, IJsonService jsonService/*,
                IKinesisDataStreamEventService eventService, CreateAppointmentCommand command*/)
    {
        _logger = logger;
        _db = appointmentDB;
        _identificationService = identificationService;
        _jsonService = jsonService;
        //_eventService = eventService;
        //_command = command;
    }

    #region Commands

    public async Task<Result<string>> CreateAsync(Domain.Entities.AppointmentEntity appointment)
    {

        try
        {
            //Move from the Entity Obect to the Model Object
            var appointmentModel = appointment.ToAppointmentModel();

            var sql = @"INSERT INTO Appointments (
                            AppointmentId
                            ,EmployeeId
                            ,RequesterEmployeeId
                            ,SchedulerEmployeeId
                            ,DOTId
                            ,AuthorizationNumber
                            ,IsProviderAuthorization
                            ,IsEmployerAuthorization
                            ,VisitReasonId
                            ,IsLinkRequired
                            ,ProviderId
                            ,DateTimeOfVisit
                            ,ExpectedDuration
                            ,PrimaryStatus
                            ,SecondaryStatus
                            ,TertiaryStatus
                            ,IsWalkIn
                            ,PONumber 
                            ,CostCenter
                            ,ContractNumber
                            ,ProjectNumber
                            ,Authorizer
                            ,IsEnabled
                            ,ModifiedBy
                            ,ModifiedDatetime
                            )
                        VALUES (
                             @Id
                            ,@EmployeeId
                            ,@RequesterEmployeeId
                            ,@SchedulerEmployeeId
                            ,@DOTId
                            ,@AuthorizationNumber
                            ,@IsProviderAuthorization
                            ,@IsEmployerAuthorization
                            ,@VisitReasonId
                            ,@IsLinkRequired
                            ,@ProviderId
                            ,@DateTimeOfVisit
                            ,@ExpectedDuration
                            ,@PrimaryStatus
                            ,@SecondaryStatus
                            ,@TertiaryStatus
                            ,@IsWalkIn
                            ,@PONumber 
                            ,@CostCenter
                            ,@ContractNumber
                            ,@ProjectNumber
                            ,@Authorizer
                            ,@IsEnabled
                            ,@ModifiedBy
                            ,@ModifiedDatetime
                            );
                SELECT AppointmentId as AppointmentId FROM Appointments Where AppointmentId = @Id;";

            _db.BeginTransaction();
            var appointmentId = await _db.ExecuteScalarAsync<string>(sql, appointmentModel);
            
            if (!string.IsNullOrWhiteSpace(appointmentId))
            {
                //protocols
                var protocols = appointment.ToProtocolsModel();

                if (protocols != null && protocols.Count > 0)
                {
                    foreach (var protocol in protocols)
                    {
                        protocol.AppointmentId = appointmentId;
                        sql = @"INSERT INTO Appointment_Protocols (
                                        AppointmentId
	                                    ,ProtocolId
	                                    )
                                    VALUES (
                                         @AppointmentId
	                                    ,@ProtocolId
	                                    );
                                    ";

                        await _db.ExecuteAsync(sql, protocol);
                    }
                }
                //Items
                var items = appointment.ToProtocolItemsModel();
                if (items != null && items.Count > 0)
                {
                    foreach (var item in items)
                    {
                        item.AppointmentId = appointmentId;
                        sql = @"INSERT INTO Appointment_ProtocolItems (
                                        AppointmentId
                                        ,ProtocolId
                                        ,ProtocolItemId
                                        ,BillingReasonId
                                        ,IsPayToClinic
                                        ,IsChargeToCustomer
	                                    )
                                    VALUES (
                                        @AppointmentId
                                        ,@ProtocolId
                                        ,@ProtocolItemId
                                        ,@BillingReasonId
                                        ,@IsPayToClinic
                                        ,@IsChargeToCustomer
	                                    );
                                   ";

                        await _db.ExecuteAsync(sql, item);
                    }
                }

                _logger.LogDebug($"Ready to do AppointmentLinks");
                //enter current linked Appointment
                if (appointment.LinkedAppointments != null && appointment.LinkedAppointments.Count > 0)
                {
                    var appointmentLinks = appointment.ToAppointmentLinkModel();
                    foreach (var link in appointmentLinks)
                    {
                        if (!string.IsNullOrEmpty(link.LinkedAppointmentId))
                        {
                            link.AppointmentId = appointmentId;
                            sql = @"INSERT INTO Appointment_Links (
                                        AppointmentId
                                        ,LinkedAppointmentId
                                        ,LinkedReasonId
	                                    )
                                    VALUES (
                                        @AppointmentId
                                        ,@LinkedAppointmentId
                                        ,@LinkedReasonId
	                                    );
                                   ";

                            await _db.ExecuteAsync(sql, link);
                        }
                    }
                }

                //preferredTime
                var preferredTimes = appointment.ToPreferredTimesModel();
                if (preferredTimes != null && preferredTimes.Count > 0)
                {
                    foreach (var preferredTime in preferredTimes)
                    {
                        preferredTime.AppointmentId = appointmentId;
                        sql = @"INSERT INTO Appointment_PreferredTimes (
                                        AppointmentId
                                        ,PreferredTimeId
                                        ,StartTime
                                        ,EndTime
                                        ,IsEnabled
                                        ,ModifiedBy
                                        ,ModifiedDatetime
	                                    )
                                    VALUES (
                                        @AppointmentId
                                        ,@PreferredTimeId
                                        ,@StartTime
                                        ,@EndTime
                                        ,@IsEnabled
                                        ,@ModifiedBy
                                        ,@ModifiedDatetime
	                                    );
                                   ";

                        await _db.ExecuteAsync(sql, preferredTime);
                    }
                }

                //preferred Day
                var preferredDays = appointment.ToPreferredDaysModel();
                if (preferredDays != null && preferredDays.Count > 0)
                {
                    foreach (var preferredDay in preferredDays)
                    {
                        preferredDay.AppointmentId = appointmentId;
                        sql = @"INSERT INTO Appointment_PreferredDays (
                                        AppointmentId
                                        ,PreferredTimeId
                                        ,Day
	                                    )
                                    VALUES (
                                        @AppointmentId
                                        ,@PreferredTimeId
                                        ,@Day
	                                    );
                                   ";

                        await _db.ExecuteAsync(sql, preferredDay);
                    }
                }

                

                //Flags
                var flags = appointment.ToFlagsModel();
                if (flags != null && flags.Count > 0)
                {
                    foreach (var flag in flags)
                    {
                        flag.AppointmentId = appointmentId;
                        sql = @"INSERT INTO Appointment_Flags (
                                        AppointmentId
                                        ,FlagId
                                        ,IsFlagValue
	                                    )
                                    VALUES (
                                        @AppointmentId
                                        ,@FlagId
                                        ,@IsFlagValue
	                                    );
                                   ";

                        await _db.ExecuteAsync(sql, flag);
                    }
                }

                //Medical Notes
                var medicalNotes = appointment.ToMedicalNotesModel();
                if (medicalNotes != null && medicalNotes.Count > 0)
                {
                    foreach (var note in medicalNotes)
                    {
                        note.AppointmentId = appointmentId;
                        sql = @"INSERT INTO Appointment_MedicalNotes (
                                        AppointmentId
                                        ,MedicalNoteId
	                                    )
                                    VALUES (
                                        @AppointmentId
                                        ,@MedicalNoteId
	                                    );
                                   ";

                        await _db.ExecuteAsync(sql, note);
                    }
                }

            }

            _db.CommitTransaction();

            return appointmentId;
        }
        catch (Exception ex)
        {
            _logger.LogDebug($"THERE WAS AN ERROR, ROLLBACK!!: " + ex.Message);
            _db.RollbackTransaction();

            throw new Exception(ex.Message, ex);
        }
    }

    public async Task<Result<string>> DeleteAsync(BaseEntity baseEntity)
    {
        try
        {
            var deleteModel = baseEntity.ToBaseModel();
            deleteModel.IsEnabled = false;

            string sql = @"SELECT AppointmentId FROM Appointments WHERE AppointmentId = @Id AND IsEnabled = @IsEnabled LIMIT 1;";
            //hit the database and make sure the record is enabled
            var result = await _db.ExecuteScalarAsync<string>(sql, new { Id = baseEntity.Id, IsEnabled = true });
            
            if (string.IsNullOrWhiteSpace(result))
            {
                return result;
            }
            
            //bool x = await UpdateIsLinkedAppiontment(deleteModel.Id, true);
            
            sql = @"         UPDATE Appointments
                                    SET IsEnabled = false
                                        , ModifiedBy = @ModifiedBy
                                        , ModifiedDatetime = @ModifiedDatetime
                                    WHERE AppointmentID = @Id;

                                    SELECT AppointmentId AS Id
                                                FROM Appointments
                                                WHERE AppointmentId = @Id;";
                        


            var medicalNotId = await _db.ExecuteScalarAsync<string>(sql, new { Id = deleteModel.Id, ModifiedBy = deleteModel.ModifiedBy, ModifiedDatetime = deleteModel.ModifiedDatetime });

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogDebug($"THERE WAS AN ERROR, ROLLBACK!!: " + ex.Message);
            throw new Exception(ex.Message, ex);
        }
    }


    //The Patch will look for any field in the json and only update those, missing fields will not be touched
    public async Task<Result<string>> PatchUpdateAsync(Domain.Entities.AppointmentEntity appointment, string? opr=null)
    {
        try
        {
            //appointmentModel should be specific to the Appointment table in the mySQL DB
            var appointmentModel = appointment.ToAppointmentModel();

            string sql = @"SELECT AppointmentId FROM Appointments WHERE AppointmentId = @Id AND IsEnabled = @IsEnabled LIMIT 1;";
            //hit the database and make sure the record is enabled
            var result = await _db.ExecuteScalarAsync<string>(sql, new { Id = appointmentModel.Id, IsEnabled = true });
            //missing, not found
            if (string.IsNullOrWhiteSpace(result))
            {
                return result;
            }

            var currentAppointment = await GetbyIdAsync(result);

            var newAppointment = new AppointmentEntity();
            newAppointment.Protocols = new List<ProtocolEntity>();
            newAppointment.Id = appointment.Id;
            newAppointment.ModifiedBy = appointment.ModifiedBy;
            newAppointment.ModifiedDatetime = appointment.ModifiedDatetime;
            //build the sql
            bool updateMainRecord = false;

            string sqlLink = "UPDATE Appointment_Links SET";

            sql = "UPDATE Appointments SET ";
            //build the dynamic sql
            //if (!String.IsNullOrEmpty(appointmentModel.EmployeeId)) { sql = $"{sql} EmployeeId = @EmployeeId, "; }

            if (appointmentModel.RequesterEmployeeId != null)
            {
                if (appointmentModel.RequesterEmployeeId != currentAppointment.Value.Value.RequesterEmployeeId)
                {
                    if (appointmentModel.RequesterEmployeeId.Trim() == "")
                    { appointmentModel.RequesterEmployeeId = null; }
                    updateMainRecord = true;
                    newAppointment.RequesterEmployeeId = appointmentModel.RequesterEmployeeId;
                    sql = $"{sql} RequesterEmployeeId = @RequesterEmployeeId, ";
                }
            }
            if (appointmentModel.SchedulerEmployeeId != null)
            {
                if (appointmentModel.SchedulerEmployeeId != currentAppointment.Value.Value.SchedulerEmployeeId)
                {
                    if (appointmentModel.SchedulerEmployeeId.Trim() == "")
                    { appointmentModel.SchedulerEmployeeId = null; }
                    newAppointment.SchedulerEmployeeId = appointmentModel.SchedulerEmployeeId;
                    updateMainRecord = true;
                    sql = $"{sql} SchedulerEmployeeId = @SchedulerEmployeeId, ";
                }
            }
            if (appointmentModel.DOTId != null)
            {
                if (appointmentModel.DOTId != currentAppointment.Value.Value.DOTId)
                {
                    if (appointmentModel.DOTId.Trim() == "")
                    { appointmentModel.DOTId = null; }
                    newAppointment.DOTId = appointmentModel.DOTId;
                    updateMainRecord = true;
                    sql = $"{sql} DOTId = @DOTId, ";
                }
            }

            if (appointmentModel.IsProviderAuthorization != null)
            {
                if (appointmentModel.IsProviderAuthorization != currentAppointment.Value.Value.IsProviderAuthorization)
                {
                    newAppointment.IsProviderAuthorization = appointmentModel.IsProviderAuthorization;
                    updateMainRecord = true;
                    sql = $"{sql} IsProviderAuthorization = @IsProviderAuthorization, ";
                }
            }

            if (appointmentModel.IsEmployerAuthorization != null)
            {
                if (appointmentModel.IsEmployerAuthorization != currentAppointment.Value.Value.IsEmployerAuthorization)
                {
                    newAppointment.IsEmployerAuthorization = appointmentModel.IsEmployerAuthorization;
                    updateMainRecord = true;
                    sql = $"{sql} IsEmployerAuthorization = @IsEmployerAuthorization, ";
                }
            }

            //VisitReasonId
            if (appointmentModel.VisitReasonId != null)
            {
                if (appointmentModel.VisitReasonId != currentAppointment.Value.Value.VisitReasonId)
                {
                    if (appointmentModel.VisitReasonId == 0)
                    {
                        appointmentModel.VisitReasonId = null;
                    }
                    newAppointment.VisitReasonId = appointmentModel.VisitReasonId;
                    updateMainRecord = true;
                    sqlLink = $"{sqlLink} VisitReasonId = @VisitReasonId, ";
                    sql = $"{sql} VisitReasonId = @VisitReasonId, ";
                }

            }
            //isLinkRequired is programatically set
            /*if (appointmentModel.IsLinkRequired != null)
            {
                if (appointmentModel.IsLinkRequired != currentAppointment.Value.Value.IsLinkRequired)
                {
                    newAppointment.IsLinkRequired = appointmentModel.IsLinkRequired;
                    updateMainRecord = true;
                    sql = $"{sql} IsLinkRequired = @IsLinkRequired, ";
                }
            }*/

            if (appointmentModel.ProviderId != null)
            {
                if (appointmentModel.ProviderId != currentAppointment.Value.Value.ProviderId)
                {
                    if (appointmentModel.ProviderId.Trim() == "")
                    { appointmentModel.ProviderId = null; }
                    newAppointment.ProviderId = appointmentModel.ProviderId;
                    updateMainRecord = true;
                    sql = $"{sql} ProviderId = @ProviderId, ";
                }
            }
            if (appointmentModel.DateTimeOfVisit != null)
            {
                if (appointmentModel.DateTimeOfVisit != currentAppointment.Value.Value.DateTimeOfVisit)
                {
                    if (appointmentModel.DateTimeOfVisit == null)
                    { appointmentModel.DateTimeOfVisit = null; }
                    newAppointment.DateTimeOfVisit = appointmentModel.DateTimeOfVisit;
                    updateMainRecord = true;
                    sqlLink = $"{sql} DateTimeOfVisit = @DateTimeOfVisit, ";
                    sql = $"{sql} DateTimeOfVisit = @DateTimeOfVisit, ";
                }
            }
            if (appointmentModel.ExpectedDuration != null)
            {
                if (appointmentModel.ExpectedDuration != currentAppointment.Value.Value.ExpectedDuration)
                {
                    if (appointmentModel.ExpectedDuration.Trim() == "")
                    { appointmentModel.ExpectedDuration = null; }
                    newAppointment.ExpectedDuration = appointmentModel.ExpectedDuration;
                    updateMainRecord = true;
                    sql = $"{sql} ExpectedDuration = @ExpectedDuration, ";
                }
            }
            //track primary status changes.
            if (appointmentModel.PrimaryStatus != null)
            {
                if (appointmentModel.PrimaryStatus != 0)
                {
                    //primary status can not be null or zero
                    if (appointmentModel.PrimaryStatus != currentAppointment.Value.Value.PrimaryStatus)
                    {
                        newAppointment.PrimaryStatus = appointmentModel.PrimaryStatus;
                        updateMainRecord = true;
                        sql = $"{sql} PrimaryStatus = @PrimaryStatus, ";

                        var sql1 = @"INSERT INTO Appointment_PrimaryStatusChanges(
                        AppointmentId
                        ,CurrentPrimaryStatus
                        ,NewPrimaryStatus
                        ,ModifiedBy
                        ,ModifiedDatetime)
                        VALUES(
                        @Id
                        ,@CurrentPrimaryStatus
                        ,@NewPrimaryStatus
                        ,@ModifiedBy
                        ,@ModifiedDatetime
                        )";

                        await _db.ExecuteAsync(sql1, new { Id = appointmentModel.Id, CurrentPrimaryStatus = currentAppointment.Value.Value.PrimaryStatus, NewPrimaryStatus = appointmentModel.PrimaryStatus, ModifiedBy = appointmentModel.ModifiedBy, ModifiedDatetime = appointmentModel.ModifiedDatetime });

                    }
                }
            }

            if (appointmentModel.SecondaryStatus != null)
            {
                if (appointmentModel.SecondaryStatus != currentAppointment.Value.Value.SecondaryStatus)
                {
                    if (appointmentModel.SecondaryStatus == 0)
                    {
                        appointmentModel.SecondaryStatus = null;
                    }
                    newAppointment.SecondaryStatus = appointmentModel.SecondaryStatus;
                    updateMainRecord = true;
                    sql = $"{sql} SecondaryStatus = @SecondaryStatus, ";
                }

            }

            if (appointmentModel.TertiaryStatus != null)
            {
                if (appointmentModel.TertiaryStatus != currentAppointment.Value.Value.TertiaryStatus)
                {
                    if (appointmentModel.TertiaryStatus == 0)
                    {
                        appointmentModel.TertiaryStatus = null;
                    }
                    newAppointment.TertiaryStatus = appointmentModel.TertiaryStatus;
                    updateMainRecord = true;
                    sql = $"{sql} TertiaryStatus = @TertiaryStatus, ";
                }

            }

            if (appointmentModel.IsWalkIn != null)
            {
                if (appointmentModel.IsWalkIn != currentAppointment.Value.Value.IsWalkIn)
                {
                    newAppointment.IsWalkIn = appointmentModel.IsWalkIn;
                    updateMainRecord = true;
                    sql = $"{sql} IsWalkIn = @IsWalkIn, ";
                }
            }
            if (appointmentModel.PONumber != null)
            {
                if (appointmentModel.PONumber != currentAppointment.Value.Value.PONumber)
                {
                    if (appointmentModel.PONumber.Trim() == "")
                    { appointmentModel.PONumber = null; }
                    newAppointment.PONumber = appointmentModel.PONumber;
                    updateMainRecord = true;
                    sql = $"{sql} PONumber = @PONumber, ";
                }
            }
            if (appointmentModel.CostCenter != null)
            {
                if (appointmentModel.CostCenter != currentAppointment.Value.Value.CostCenter)
                {
                    if (appointmentModel.CostCenter.Trim() == "")
                    { appointmentModel.CostCenter = null; }
                    newAppointment.CostCenter = appointmentModel.CostCenter;
                    updateMainRecord = true;
                    sql = $"{sql} CostCenter = @CostCenter, ";
                }
            }
            if (appointmentModel.ContractNumber != null)
            {
                if (appointmentModel.ContractNumber != currentAppointment.Value.Value.ContractNumber)
                {
                    if (appointmentModel.ContractNumber.Trim() == "")
                    { appointmentModel.ContractNumber = null; }
                    newAppointment.ContractNumber = appointmentModel.ContractNumber;
                    updateMainRecord = true;
                    sql = $"{sql} ContractNumber = @ContractNumber, ";
                }
            }
            if (appointmentModel.ProjectNumber != null)
            {
                if (appointmentModel.ProjectNumber != currentAppointment.Value.Value.ProjectNumber)
                {
                    if (appointmentModel.ProjectNumber == "")
                    { appointmentModel.ProjectNumber = null; }
                    newAppointment.ProjectNumber = appointmentModel.ProjectNumber;
                    updateMainRecord = true;
                    sql = $"{sql} ProjectNumber = @ProjectNumber, ";
                }
            }
            if (appointmentModel.Authorizer != null)
            {
                if (appointmentModel.Authorizer != currentAppointment.Value.Value.Authorizer)
                {
                    if (appointmentModel.Authorizer.Trim() == "")
                    { appointmentModel.Authorizer = null; }
                    newAppointment.Authorizer = appointmentModel.Authorizer;
                    updateMainRecord = true;
                    sql = $"{sql} Authorizer = @Authorizer, ";
                }
            }

            //add the Identity Fields
            sql = $"{sql} IsEnabled = @IsEnabled, ModifiedBy = @ModifiedBy, ModifiedDateTime = @ModifiedDatetime WHERE AppointmentId = @Id;";

            _db.BeginTransaction();
            
            //something changed, update appointment
            if (updateMainRecord)
            { await _db.ExecuteAsync(sql, appointmentModel); }

            _logger.LogInformation($"READY TO LOOK AT PROTOCOLS");
            //evaluate protocols
            if (appointment.Protocols != null && appointment.Protocols.Count > 0)
            {
                //found protocols, evaluate
                _logger.LogInformation($"FOUND SOME PROTOCOLS");
                foreach (var protocol in appointment.Protocols)
                {
                    _logger.LogInformation($"CYCLEING THROUGH PROTOCOLS: {protocol.ProtocolId}");
                    if (currentAppointment.Value.Value.Protocols != null)
                    {   //see if 
                        var currentProtocol = currentAppointment.Value.Value.Protocols.FirstOrDefault(i => i.ProtocolId == protocol.ProtocolId);
                        if (currentProtocol != null)
                        {
                            if (protocol.Action == null ? false : protocol.Action.ToUpper() == "DELETE")
                            {
                                //delete the protocol and the protocol's items
                                sql = @"DELETE FROM Appointment_Protocols WHERE AppointmentId = @AppointmentId AND ProtocolId = @ProtocolId;
                                    DELETE FROM Appointment_ProtocolItems WHERE AppointmentId = @AppointmentId AND ProtocolId = @ProtocolId;";
                                var protocolModel = protocol.ToProtocolModel(appointment.Id);
                                await _db.ExecuteAsync(sql, protocolModel);
                            }
                            else
                            {
                                //you are never going to update a protocol, there's only one field
                            }
                        }
                        else
                        {
                            _logger.LogInformation($"ADD IT PROTOCOL");
                            //there's no protocols, so add this one
                            if (!(protocol.Action == null ? false : protocol.Action.ToUpper() != "DELETE"))
                            {
                                sql = @"INSERT INTO Appointment_Protocols (
                                    AppointmentId
	                                ,ProtocolId
	                                )
                                    VALUES (
                                     @AppointmentId
	                                ,@ProtocolId
	                                );
                                ";
                                var protocolModel = protocol.ToProtocolModel(appointment.Id);
                                await _db.ExecuteAsync(sql, protocolModel);
                            }
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"ADD A PROTOCOL");
                        //there's no protocols, so add this one
                        if (!(protocol.Action == null ? false : protocol.Action.ToUpper() != "DELETE"))
                        {
                            sql = @"INSERT INTO Appointment_Protocols (
                                    AppointmentId
	                                ,ProtocolId
	                                )
                                    VALUES (
                                     @AppointmentId
	                                ,@ProtocolId
	                                );
                                ";
                            var protocolModel = protocol.ToProtocolModel(appointment.Id);
                            await _db.ExecuteAsync(sql, protocolModel);
                        }
                    }

                    _logger.LogInformation($"EVALUATE ITEMS");
                    //evaluate the protocols items
                    if (protocol.ProtocolItems != null)
                    {
                        if (currentAppointment.Value.Value.Protocols != null)
                        {
                            var currentProtocol = currentAppointment.Value.Value.Protocols.FirstOrDefault(i => i.ProtocolId == protocol.ProtocolId);
                            if (currentProtocol != null)
                            {
                                foreach (var protocolItem in protocol.ProtocolItems)
                                {
                                    if (currentProtocol.ProtocolItems != null)
                                    {
                                        var currentItem = currentProtocol.ProtocolItems.FirstOrDefault(i => i.ProtocolItemId == protocolItem.ProtocolItemId);
                                        if (currentItem != null)
                                        {
                                            if (protocolItem.Action == null ? false : protocolItem.Action.ToUpper() == "DELETE")
                                            {  
                                                sql = @"DELETE FROM Appointment_ProtocolItems WHERE AppointmentId = @AppointmentId AND ProtocolId = @ProtocolId AND ProtocolItemId = @ProtocolItemId";

                                                var itemModel = protocolItem.ToProtocolItemModel(appointment.Id, protocol.ProtocolId);
                                                await _db.ExecuteAsync(sql, itemModel);
                                            }
                                            else
                                            {
                                                bool isChanged = false;
                                                sql = "UPDATE Appointment_ProtocolItems SET ";

                                                if (protocolItem.BillingReasonId != null) { if (protocolItem.BillingReasonId != currentItem.BillingReasonId) { sql = $"{sql} BillingReasonId = @BillingReasonId, ";  isChanged = true; } }
                                                if (protocolItem.IsChargeToCustomer != null) { if (protocolItem.IsChargeToCustomer != currentItem.IsChargeToCustomer) { sql = $"{sql} IsChargeToCustomer = @IsChargeToCustomer, "; isChanged = true; } }
                                                if (protocolItem.IsPayToClinic != null) { if (protocolItem.IsPayToClinic != currentItem.IsPayToClinic) { sql = $"{sql} IsPayToClinic = @IsPayToClinic, "; isChanged = true; } }

                                                sql = $"{sql} ProtocolItemId = @ProtocolItemId WHERE AppointmentId = @AppointmentId AND ProtocolId = @ProtocolId AND ProtocolItemId = @ProtocolItemId;";
                                                if (isChanged)
                                                {
                                                    var itemModel = protocolItem.ToProtocolItemModel(appointment.Id, protocol.ProtocolId);
                                                    await _db.ExecuteAsync(sql, itemModel);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            //didn't find it, add it
                                            if (!(protocolItem.Action == null ? false : protocolItem.Action.ToUpper() == "DELETE"))
                                            {
                                                sql = @"INSERT INTO Appointment_ProtocolItems (
                                                    AppointmentId
                                                    ,ProtocolId
                                                    ,ProtocolItemId
                                                    ,BillingReasonId
                                                    ,IsPayToClinic
                                                    ,IsChargeToCustomer
                                                    )
                                                    VALUES (
                                                     @AppointmentId
                                                    ,@ProtocolId
                                                    ,@ProtocolItemId
                                                    ,@BillingReasonId
                                                    ,@IsPayToClinic
                                                    ,@IsChargeToCustomer
                                                    );
                                                ";

                                                var itemModel = protocolItem.ToProtocolItemModel(appointment.Id, protocol.ProtocolId);
                                                await _db.ExecuteAsync(sql, itemModel);

                                            }
                                        }
                                    }
                                    else
                                    {
                                        //add everything
                                        foreach (var itemId in protocol.ProtocolItems)
                                        {
                                            if (!(itemId.Action == null ? false : itemId.Action.ToUpper() == "DELETE"))
                                            {
                                                sql = @"INSERT INTO Appointment_ProtocolItems (
                                                    AppointmentId
                                                    ,ProtocolId
                                                    ,ProtocolItemId
                                                    ,BillingReasonId
                                                    ,IsPayToClinic
                                                    ,IsChargeToCustomer
                                                    )
                                                    VALUES (
                                                     @AppointmentId
                                                    ,@ProtocolId
                                                    ,@ProtocolItemId
                                                    ,@BillingReasonId
                                                    ,@IsPayToClinic
                                                    ,@IsChargeToCustomer
                                                    );
                                                ";

                                                var itemModel = itemId.ToProtocolItemModel(appointment.Id, protocol.ProtocolId);
                                                await _db.ExecuteAsync(sql, itemModel);
                                            }
                                        }
                                    }
                                }

                            }
                            else
                            {
                                //add everything
                                foreach (var itemId in protocol.ProtocolItems)
                                {
                                    if (!(itemId.Action == null ? false : itemId.Action.ToUpper() == "DELETE"))
                                    {
                                        sql = @"INSERT INTO Appointment_ProtocolItems (
                                                    AppointmentId
                                                    ,ProtocolId
                                                    ,ProtocolItemId
                                                    ,BillingReasonId
                                                    ,IsPayToClinic
                                                    ,IsChargeToCustomer
                                                    )
                                                    VALUES (
                                                     @AppointmentId
                                                    ,@ProtocolId
                                                    ,@ProtocolItemId
                                                    ,@BillingReasonId
                                                    ,@IsPayToClinic
                                                    ,@IsChargeToCustomer
                                                    );
                                                ";

                                        var itemModel = itemId.ToProtocolItemModel(appointment.Id, protocol.ProtocolId);
                                        await _db.ExecuteAsync(sql, itemModel);
                                    }
                                }
                            }
                        }
                        else
                        {
                            //add everything
                            foreach (var itemId in protocol.ProtocolItems)
                            {
                                if (!(itemId.Action == null ? false : itemId.Action.ToUpper() == "DELETE"))
                                {
                                    sql = @"INSERT INTO Appointment_ProtocolItems (
                                                    AppointmentId
                                                    ,ProtocolId
                                                    ,ProtocolItemId
                                                    ,BillingReasonId
                                                    ,IsPayToClinic
                                                    ,IsChargeToCustomer
                                                    )
                                                    VALUES (
                                                     @AppointmentId
                                                    ,@ProtocolId
                                                    ,@ProtocolItemId
                                                    ,@BillingReasonId
                                                    ,@IsPayToClinic
                                                    ,@IsChargeToCustomer
                                                    );
                                                ";

                                    if (newAppointment.Protocols == null) { newAppointment.Protocols = new List<ProtocolEntity>(); };

                                    var itemModel = itemId.ToProtocolItemModel(appointment.Id, protocol.ProtocolId);
                                    await _db.ExecuteAsync(sql, itemModel);
                                }
                            }
                        }
                    }
                }
            }

            //Linked Appointments
            //used to evaluate the isLinkRequired flag in the main record
            //bool isLinkRequiredChanged = false;
            if (appointment.LinkedAppointments != null && appointment.LinkedAppointments.Count > 0)
            {
                if (currentAppointment.Value.Value.LinkedAppointments != null)
                {
                    foreach (var link in appointment.LinkedAppointments)
                    {
                        var currentLink = currentAppointment.Value.Value.LinkedAppointments.FirstOrDefault(i => i.LinkedAppointmentId == link.LinkedAppointmentId);

                        if (currentLink != null)
                        {   //found it
                            if (!string.IsNullOrEmpty(link.Action) && link.Action.ToUpper() == "DELETE")
                            {   //delete the item children
                                sql = @"DELETE FROM Appointment_Links WHERE AppointmentId = @AppointmentId AND LinkedAppointmentId = @LinkedAppointmentId";
                                var linkedModel = link.ToLinkedModel(appointment.Id);
                                await _db.ExecuteAsync(sql, linkedModel);
                                //isLinkRequiredChanged = true;
                            }
                            else
                            {
                                //did the link reason change?
                                if (link.LinkedReasonId != null && link.LinkedReasonId != currentLink.LinkedReasonId)
                                {
                                    sql = "UPDATE Appointment_Links SET LinkedReasonId = @LinkedReasonId WHERE AppointmentId = @AppointmentId AND LinkedAppointmentId = @LinkedAppointmentId;";
                                    var linkedModel = link.ToLinkedModel(appointment.Id);
                                    await _db.ExecuteAsync(sql, linkedModel);
                                    //isLinkRequiredChanged = true;
                                }
                            }
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(link.Action) || link.Action?.ToUpper() != "DELETE")
                            {
                                //didn't find it, so add it
                                sql = @"INSERT INTO Appointment_Links (
                                AppointmentId
	                            ,LinkedAppointmentId
                                ,LinkedReasonId
	                            )
                                VALUES (
                                 @AppointmentId
	                            ,@LinkedAppointmentId
                                ,@LinkedReasonId
	                            );
                            ";
                                var linkModel = link.ToLinkedModel(appointment.Id);
                                await _db.ExecuteAsync(sql, linkModel);
                                //isLinkRequiredChanged = true;
                            }
                        }
                    }
                }
                else
                {
                    //add everything
                    foreach (var link in appointment.LinkedAppointments)
                    {
                        sql = @"INSERT INTO Appointment_Links (
                                AppointmentId
	                            ,LinkedAppointmentId
                                ,LinkedReasonId
	                            )
                                VALUES (
                                 @AppointmentId
	                            ,@LinkedAppointmentId
                                ,@LinkedReasonId
	                            );
                            ";
                        var linkModel = link.ToLinkedModel(appointment.Id);
                        await _db.ExecuteAsync(sql, linkModel);
                        //isLinkRequiredChanged = true;
                    }
                }
            }

        
            //Preferrred Times
            

            if (appointment.PreferredTimes != null && appointment.PreferredTimes.Count() > 0)
            {
                if (currentAppointment.Value.Value.PreferredTimes != null)
                {
                    foreach (var preferredTime in appointment.PreferredTimes)
                    {
                        _logger.LogInformation($"EVALUATING PREFERRED TIMES: {preferredTime.PreferredTimeId}");
                        //see if the current preferred time exists
                        var currentTime = currentAppointment.Value.Value.PreferredTimes.FirstOrDefault(i => i.PreferredTimeId == preferredTime.PreferredTimeId);
                        if (currentTime != null)
                        {
                            _logger.LogInformation($"FOUND PREFERRED TIMES: {preferredTime.PreferredTimeId}");
                            //found it, should we delete it?
                            if (preferredTime.Action == null ? false : preferredTime.Action.ToUpper() == "DELETE")
                            {  
                                //soft delete
                                sql = @"UPDATE Appointment_PreferredTimes
                                        SET IsEnabled = false
                                        , ModifiedBy = @ModifiedBy
                                        , ModifiedDatetime = @ModifiedDatetime
                                    WHERE PreferredTimeId = @PreferredTimeId;";

                                var preferredTimeModel = preferredTime.ToPreferredTimeModel(appointment.Id);
                                await _db.ExecuteAsync(sql, preferredTimeModel);
                            }
                            else
                            {
                                //found a matching preferred time, has anything changed?
                                bool isPreferredTimeChanged = false;
                                sql = @"Update Appointment_PreferredTimes SET";
                                if(currentTime.StartTime != preferredTime.StartTime)
                                {
                                    sql = $"{sql} StartTime = @StartTime, ";
                                    isPreferredTimeChanged = true;
                                }

                                if(currentTime.EndTime != preferredTime.EndTime)
                                {
                                    sql = $"{sql} EndTime = @EndTime, ";
                                    isPreferredTimeChanged = true;
                                }

                                if(isPreferredTimeChanged)
                                {
                                    sql = $"{sql} PreferredTimeId = @PreferredTimeId WHERE AppointmentID = @Id AND PreferredTimeId = @PreferredTimeId;";

                                    var preferredTimeModel = preferredTime.ToPreferredTimeModel(appointment.Id);
                                    await _db.ExecuteAsync(sql, preferredTimeModel);
                                }

                                //evaluate days
                                if(preferredTime.PreferredDays != null)
                                {
                                    if(currentTime.PreferredDays != null)
                                    {
                                        foreach (var day in preferredTime.PreferredDays)
                                        {
                                            var currentDay = currentTime.PreferredDays.FirstOrDefault(i => i.Day == day.Day);
                                            if(currentDay != null)
                                            {
                                                if(day.Action != null && day.Action.ToUpper() == "DELETE")
                                                {
                                                    sql = @"DELETE FROM Appointment_PreferredDays
                                                            WHERE PreferredTimeId = @PreferredTimeId
                                                            AND Day = @Day;";

                                                    await _db.ExecuteAsync(sql, new {PreferredTimeId = preferredTime.PreferredTimeId, Day = day.Day });
                                                }
                                            }
                                            else
                                            {
                                                if (day.Action == null || day.Action.ToUpper() != "DELETE")
                                                {
                                                    sql = @"INSERT INTO Appointment_PreferredDays (
                                                    AppointmentId
                                                    ,PreferredTimeId
                                                    ,Day
	                                                )
                                                VALUES (
                                                    @AppointmentId
                                                    ,@PreferredTimeId
                                                    ,@Day
	                                                ); ";

                                                    await _db.ExecuteAsync(sql, new { AppointmentId = appointment.Id, PreferredTimeId = preferredTime.PreferredTimeId, Day = day.Day });
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //add all the days if not set to delete
                                        foreach (var day in preferredTime.PreferredDays)
                                        {
                                            if (day.Action == null || day.Action.ToUpper() != "DELETE")
                                            {
                                                sql = @"INSERT INTO Appointment_PreferredDays (
                                                    AppointmentId
                                                    ,PreferredTimeId
                                                    ,Day
	                                                )
                                                VALUES (
                                                    @AppointmentId
                                                    ,@PreferredTimeId
                                                    ,@Day
	                                                ); ";

                                                await _db.ExecuteAsync(sql, new { AppointmentId = appointment.Id, PreferredTimeId = preferredTime.PreferredTimeId, Day = day.Day });
                                            }
                                        }
                                    }

                                }
                                else
                                {
                                    //there 
                                }
                            }
                        }
                        else
                        {
                            //couldn't find the current preferred time so add it
                            //make sure it doesn't have an action delete
                            if (!(preferredTime.Action == null ? false : preferredTime.Action.ToUpper() == "DELETE"))
                            {
                                sql = @"INSERT INTO Appointment_PreferredTimes (
                                        AppointmentId
                                        ,PreferredTimeId
                                        ,StartTime
                                        ,EndTime
                                        ,IsEnabled
                                        ,ModifiedBy
                                        ,ModifiedDatetime
	                                    )
                                    VALUES (
                                        @AppointmentId
                                        ,@PreferredTimeId
                                        ,@StartTime
                                        ,@EndTime
                                        ,@IsEnabled
                                        ,@ModifiedBy
                                        ,@ModifiedDatetime
	                                    );
                                   ";

                                var preferredTimeModel = preferredTime.ToPreferredTimeModel(appointment.Id);
                                await _db.ExecuteAsync(sql, preferredTimeModel);

                                if (preferredTime.PreferredDays != null)
                                {
                                    foreach(var day in preferredTime.PreferredDays)
                                    {
                                        sql = @"INSERT INTO Appointment_PreferredDays (
                                        AppointmentId
                                        ,PreferredTimeId
                                        ,Day
	                                    )
                                    VALUES (
                                        @AppointmentId
                                        ,@PreferredTimeId
                                        ,@Day
	                                    );
                                            ";

                                        await _db.ExecuteAsync(sql, new {AppointmentId = appointment.Id, PreferredTimeId = preferredTime.PreferredTimeId, Day = day.Day });
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    //add all
                    foreach (var preferredTime in appointment.PreferredTimes)
                    {                       
                        if (!(preferredTime.Action == null ? false : preferredTime.Action.ToUpper() == "DELETE"))
                        {
                            sql = @"INSERT INTO Appointment_PreferredTimes (
                                        AppointmentId
                                        ,PreferredTimeId
                                        ,StartTime
                                        ,EndTime
                                        ,IsEnabled
                                        ,ModifiedBy
                                        ,ModifiedDatetime
	                                    )
                                    VALUES (
                                        @AppointmentId
                                        ,@PreferredTimeId
                                        ,@StartTime
                                        ,@EndTime
                                        ,@IsEnabled
                                        ,@ModifiedBy
                                        ,@ModifiedDatetime
	                                    );
                                   ";

                            var preferredTimeModel = preferredTime.ToPreferredTimeModel(appointment.Id);
                            await _db.ExecuteAsync(sql, preferredTimeModel);

                            if (preferredTime.PreferredDays != null)
                            {
                                foreach (var day in preferredTime.PreferredDays)
                                {
                                    sql = @"INSERT INTO Appointment_PreferredDays (
                                        AppointmentId
                                        ,PreferredTimeId
                                        ,Day
	                                    )
                                    VALUES (
                                        @AppointmentId
                                        ,@PreferredTimeId
                                        ,@Day
	                                    );
                                            ";

                                    await _db.ExecuteAsync(sql, new { AppointmentId = appointment.Id, PreferredTimeId = preferredTime.PreferredTimeId, Day = day.Day });
                                }
                            }
                        }
                    }
                }
            }
                
            
            //var flagIdModels = appointment.ToFlagsModel();

            if (appointment.Flags != null && appointment.Flags.Count > 0)
            {
                if (currentAppointment.Value.Value.Flags != null)
                {
                    foreach (var flag in appointment.Flags)
                    {
                        var currentFlag = currentAppointment.Value.Value.Flags.FirstOrDefault(i => i.FlagId == flag.FlagId);

                        if (currentFlag != null)
                        {
                            if (flag.Action == null ? false : flag.Action.ToUpper() == "DELETE")
                            {   //delete the item children
                                sql = @"DELETE FROM Appointment_Flags WHERE AppointmentId = @AppointmentId AND FlagId = @FlagId";
                                var flagModel = flag.ToFlagModel(appointment.Id);
                                await _db.ExecuteAsync(sql, flagModel);
                            }
                            else
                            {
                                bool isChanged = false;
                                sql = "UPDATE Appointment_Flags SET ";
                                if (flag.IsFlagValue != null) { if (flag.IsFlagValue != currentFlag.IsFlagValue) { sql = $"{sql} IsFlagValue = @IsFlagValue, "; isChanged = true; } }
                                sql = $"{sql} FlagId = @FlagId WHERE AppointmentId = @AppointmentId AND FlagId = @FlagId;";
                                if (isChanged)
                                {
                                    var flagModel = flag.ToFlagModel(appointment.Id);
                                    await _db.ExecuteAsync(sql, flagModel);
                                }
                            }
                        }
                        else
                        {
                            if (!(flag.Action == null ? false : flag.Action.ToUpper() == "DELETE"))
                            {
                                sql = @"INSERT INTO Appointment_Flags (
                                    AppointmentId
	                                ,FlagId
                                    ,IsFlagValue
	                                )
                                    VALUES (
                                     @AppointmentId
	                                ,@FlagId
                                    ,@IsFlagValue
	                                );
                                ";
                                var flagModel = flag.ToFlagModel(appointment.Id);
                                await _db.ExecuteAsync(sql, flagModel);
                            }
                        }
                    }
                }
                else
                {
                    foreach (var flag in appointment.Flags)
                    {
                        if (!(flag.Action == null ? false : flag.Action.ToUpper() == "DELETE"))
                        {
                            sql = @"INSERT INTO Appointment_Flags (
                                AppointmentId
	                            ,FlagId
                                ,IsFlagValue
	                            )
                                VALUES (
                                 @AppointmentId
	                            ,@FlagId
                                ,@IsFlagValue
	                            );
                            ";
                            var flagModel = flag.ToFlagModel(appointment.Id);
                            await _db.ExecuteAsync(sql, flagModel);
                        }
                    }
                }
            }
                
            //Insert the NOTEID if missing
            if (appointment.MedicalNotes != null && appointment.MedicalNotes.Count > 0)
            {
                if (currentAppointment.Value.Value.MedicalNotes != null)
                {
                    foreach (var note in appointment.MedicalNotes)
                    {
                        var currentNote = currentAppointment.Value.Value.MedicalNotes.FirstOrDefault(i => i.MedicalNoteId == note.MedicalNoteId);

                        if (currentNote != null)
                        {
                            if (note.Action == null ? false : note.Action.ToUpper() == "DELETE")
                            {   //delete the item children
                                sql = @"DELETE FROM Appointment_MedicalNotes WHERE AppointmentId = @AppointmentId AND MedicalNoteId = @MedicalNoteId";
                                var noteModel = note.ToMedicalNoteModel(appointment.Id);
                                await _db.ExecuteAsync(sql, noteModel);
                            }
                        }
                        else
                        {
                            if (!(note.Action == null ? false : note.Action.ToUpper() == "DELETE"))
                            {
                                sql = @"INSERT INTO Appointment_MedicalNotes (
                                AppointmentId
                                ,MedicalNoteId
	                            )
                                VALUES (
                                 @AppointmentId
                                ,@MedicalNoteId
	                            );
                            ";
                                var noteModel = note.ToMedicalNoteModel(appointment.Id);
                                await _db.ExecuteAsync(sql, noteModel);
                            }
                        }
                    }
                    
                } 
                else
                {
                    foreach (var note in appointment.MedicalNotes)
                    {
                        if (!(note.Action == null ? false : note.Action.ToUpper() == "DELETE"))
                        {
                            sql = @"INSERT INTO Appointment_MedicalNotes (
                                AppointmentId
                                ,MedicalNoteId
	                            )
                                VALUES (
                                 @AppointmentId
                                ,@MedicalNoteId
	                            );
                            ";
                            var noteModel = note.ToMedicalNoteModel(appointment.Id);
                            await _db.ExecuteAsync(sql, noteModel);
                        }
                    }
                }
            }

            _db.CommitTransaction();

            return result;
        }
        catch (Exception ex)
        {
            //ToDo: Log

            _db.RollbackTransaction();

            throw new Exception(ex.Message, ex);
        }

    }
    //Update or PUT will update all fields in a record, essentially replacing the old record but keeping the Id
    public async Task<Result<string>> UpdateAsync(Domain.Entities.AppointmentEntity appointment)
    {
        try
        {
            //appointmentModel should be specific to the Protcols table in the mySQL DB

            string sql = @"SELECT AppointmentID FROM Appointments WHERE AppointmentID = @Id AND IsEnabled = @IsEnabled LIMIT 1;";
            //hit the database and make sure the record is enabled
            var result = await _db.ExecuteScalarAsync<string>(sql, new { Id = appointment.Id, IsEnabled = true });

            if (string.IsNullOrWhiteSpace(result))
            { 
                return result;
            }
            //record exist, get the current state
            var currentAppointment = await GetbyIdAsync(result);

            //create the record to send to the Patch
            Domain.Entities.AppointmentEntity newAppointment = new Domain.Entities.AppointmentEntity();
            newAppointment.Id = appointment.Id;
            newAppointment.ModifiedBy = appointment.ModifiedBy;
            newAppointment.IsEnabled = appointment.IsEnabled;
            newAppointment.ModifiedDatetime = appointment.ModifiedDatetime;

            //compare and evaluate
            if (!String.IsNullOrEmpty(appointment.EmployeeId))
            {
                if (appointment.EmployeeId != currentAppointment.Value.Value.EmployeeId)
                {
                    //you can not change EmployeeId, log in the future !!how dare they
                    //newAppointment.EmployeeId = appointment.EmployeeId;
                }
            }
            else
            {
                if (!String.IsNullOrEmpty(currentAppointment.Value.Value.EmployeeId))
                {
                    //you can not change EmployeeId
                    //newAppointment.RequesterEmployeeId = " ";
                }
            }

            //if incoming value same as current, value should be null, empty string signifies a delete in the db
            if (!String.IsNullOrEmpty(appointment.RequesterEmployeeId))
            {
                if (appointment.RequesterEmployeeId != currentAppointment.Value.Value.RequesterEmployeeId) { newAppointment.RequesterEmployeeId = appointment.RequesterEmployeeId; }
            }
            else
            {
                if (!String.IsNullOrEmpty(currentAppointment.Value.Value.RequesterEmployeeId)) { newAppointment.RequesterEmployeeId = ""; }
            }

            if (!String.IsNullOrEmpty(appointment.SchedulerEmployeeId))
            {
                if (appointment.SchedulerEmployeeId != currentAppointment.Value.Value.RequesterEmployeeId) { newAppointment.SchedulerEmployeeId = appointment.SchedulerEmployeeId; }
            }
            else
            {
                if (!String.IsNullOrEmpty(currentAppointment.Value.Value.SchedulerEmployeeId)) { newAppointment.SchedulerEmployeeId = ""; }
            }

            if (!String.IsNullOrEmpty(appointment.DOTId))
            {
                if (appointment.DOTId != currentAppointment.Value.Value.DOTId) { newAppointment.DOTId = appointment.DOTId; }
            }
            else
            {
                if (!String.IsNullOrEmpty(currentAppointment.Value.Value.DOTId)) { newAppointment.DOTId = ""; }
            }

            if (appointment.IsProviderAuthorization != null)
            {
                if (appointment.IsProviderAuthorization != currentAppointment.Value.Value.IsProviderAuthorization) { newAppointment.IsProviderAuthorization = appointment.IsProviderAuthorization; }
            }

            if (appointment.IsEmployerAuthorization != null)
            {
                if (appointment.IsEmployerAuthorization != currentAppointment.Value.Value.IsEmployerAuthorization) { newAppointment.IsEmployerAuthorization = appointment.IsEmployerAuthorization; }
            }

            //VisitReasonId
            if (appointment.VisitReasonId != null)
            {
                if (appointment.VisitReasonId != 0)
                {
                    if (appointment.VisitReasonId != currentAppointment.Value.Value.VisitReasonId) { newAppointment.VisitReasonId = appointment.VisitReasonId; }
                }
            }
            //IsLinkRequired
            if (appointment.IsLinkRequired != null)
            {
                if (appointment.IsLinkRequired != currentAppointment.Value.Value.IsLinkRequired) { newAppointment.IsLinkRequired = appointment.IsLinkRequired; }
            }

            if (!String.IsNullOrEmpty(appointment.ProviderId))
            {
                if (appointment.ProviderId != currentAppointment.Value.Value.ProviderId) { newAppointment.ProviderId = appointment.ProviderId; }
            }
            else
            {
                if (!String.IsNullOrEmpty(currentAppointment.Value.Value.ProviderId)) { newAppointment.ProviderId = ""; }
            }

            if (appointment.DateTimeOfVisit != null)
            {
                if (appointment.DateTimeOfVisit != currentAppointment.Value.Value.DateTimeOfVisit) { newAppointment.DateTimeOfVisit = appointment.DateTimeOfVisit; }
            }
            else
            {
                if (currentAppointment.Value.Value.DateTimeOfVisit != null)
                {   
                    newAppointment.DateTimeOfVisit = new DateTime();
                }
            }
            if (!String.IsNullOrEmpty(appointment.ExpectedDuration))
            {
                if (appointment.ExpectedDuration != currentAppointment.Value.Value.ExpectedDuration) { newAppointment.ExpectedDuration = appointment.ExpectedDuration; }
            }
            else
            {
                if (!String.IsNullOrEmpty(currentAppointment.Value.Value.ExpectedDuration)) { newAppointment.ExpectedDuration = ""; }
            }

            if (appointment.PrimaryStatus != null)
            {
                if (appointment.PrimaryStatus != 0)
                {
                    if (appointment.PrimaryStatus != currentAppointment.Value.Value.PrimaryStatus) { newAppointment.PrimaryStatus = appointment.PrimaryStatus; }
                }
            }

            if (appointment.SecondaryStatus != null)
            { 
                if (appointment.SecondaryStatus != 0)
                {
                    if (appointment.SecondaryStatus != currentAppointment.Value.Value.SecondaryStatus) { newAppointment.SecondaryStatus = appointment.SecondaryStatus; }
                }
            }

            if (appointment.TertiaryStatus != null)
            {
                if (appointment.TertiaryStatus != 0)
                {
                    if (appointment.TertiaryStatus != currentAppointment.Value.Value.TertiaryStatus) { newAppointment.TertiaryStatus = appointment.TertiaryStatus; }
                }
            }

            if (appointment.IsWalkIn != null)
            {
                if (appointment.IsWalkIn != currentAppointment.Value.Value.IsWalkIn) { newAppointment.IsWalkIn = appointment.IsWalkIn; }
            }

            if (!String.IsNullOrEmpty(appointment.PONumber))
            {
                if (appointment.PONumber != currentAppointment.Value.Value.PONumber) { newAppointment.PONumber = appointment.PONumber; }
            }
            else
            {
                if (!String.IsNullOrEmpty(currentAppointment.Value.Value.PONumber)) { newAppointment.PONumber = ""; }
            }

            if (!String.IsNullOrEmpty(appointment.CostCenter))
            {
                if (appointment.CostCenter != currentAppointment.Value.Value.CostCenter) { newAppointment.CostCenter = appointment.CostCenter; }
            }
            else
            {
                if (!String.IsNullOrEmpty(currentAppointment.Value.Value.CostCenter)) { newAppointment.CostCenter = ""; }
            }

            if (!String.IsNullOrEmpty(appointment.ContractNumber))
            {
                if (appointment.ContractNumber != currentAppointment.Value.Value.ContractNumber) { newAppointment.ContractNumber = appointment.ContractNumber; }
            }
            else
            {
                if (!String.IsNullOrEmpty(currentAppointment.Value.Value.ContractNumber)) { newAppointment.ContractNumber = ""; }
            }

            if (!String.IsNullOrEmpty(appointment.ProjectNumber))
            {
                if (appointment.ProjectNumber != currentAppointment.Value.Value.ProjectNumber) { newAppointment.ProjectNumber = appointment.ProjectNumber; }
            }
            else
            {
                if (!String.IsNullOrEmpty(currentAppointment.Value.Value.ProjectNumber)) { newAppointment.ProjectNumber = ""; }
            }

            if (!String.IsNullOrEmpty(appointment.Authorizer))
            {
                if (appointment.Authorizer != currentAppointment.Value.Value.Authorizer) { newAppointment.Authorizer = appointment.Authorizer; }
            }
            else
            {
                if (!String.IsNullOrEmpty(currentAppointment.Value.Value.Authorizer)) { newAppointment.Authorizer = ""; }
            }

            //See if you want to delete any Protocol
            if (currentAppointment.Value.Value.Protocols != null)
            {   //there are protocols incoming
                if (appointment.Protocols != null)
                {
                    foreach (var protocolId in currentAppointment.Value.Value.Protocols)
                    {   //look for any protocol that exists in current, but not incoming
                        if (!appointment.Protocols.Any(cus => cus.ProtocolId == protocolId.ProtocolId))
                        {   //remove it
                            if (newAppointment.Protocols == null) { newAppointment.Protocols = new List<ProtocolEntity>(); }
                            newAppointment.Protocols.Add(new ProtocolEntity { Action = "delete", ProtocolId = protocolId.ProtocolId });
                            
                        }
                    }
                }
                else
                {   //remove all protocolIds that existed before
                    foreach (var protocolId in currentAppointment.Value.Value.Protocols)
                    {
                        if (newAppointment.Protocols == null) { newAppointment.Protocols = new List<ProtocolEntity>(); }
                        newAppointment.Protocols.Add(new ProtocolEntity { Action = "delete", ProtocolId = protocolId.ProtocolId });
                       
                    }
                }
            }

            if (appointment.Protocols != null)
            {   //either evaluate or just add everything
                if (currentAppointment.Value.Value.Protocols != null)
                {
                    foreach (var protocolId in appointment.Protocols)
                    {  //get the protocol that matches
                        var currentProtocol = currentAppointment.Value.Value.Protocols.FirstOrDefault(t => t.ProtocolId == protocolId.ProtocolId);
                        //if it doesn't match anything, add it
                        if (currentProtocol != null)
                        {
                            bool changed = false;
                            var newProtocolId = new ProtocolEntity();
                            newProtocolId.ProtocolId = currentProtocol.ProtocolId;
                            //look for items to delete
                            if (currentProtocol.ProtocolItems != null)
                            {
                                if (protocolId.ProtocolItems != null)
                                {
                                    foreach (var itemId in currentProtocol.ProtocolItems)
                                    {   //look for any protocol that exists in current, but not incoming
                                        if (!protocolId.ProtocolItems.Any(cus => (cus.ProtocolItemId == itemId.ProtocolItemId)))
                                        {
                                            if (newProtocolId.ProtocolItems == null) { newProtocolId.ProtocolItems = new List<ProtocolItemEntity>(); }
                                            newProtocolId.ProtocolItems.Add(new ProtocolItemEntity { Action = "delete", ProtocolItemId = itemId.ProtocolItemId });
                                            changed = true;
                                        }
                                        else
                                        {
                                            var item = protocolId.ProtocolItems.FirstOrDefault(t => t.ProtocolItemId == itemId.ProtocolItemId);
                                            if (item != null)
                                            {
                                                if (newProtocolId.ProtocolItems == null) { newProtocolId.ProtocolItems = new List<ProtocolItemEntity>(); }
                                                newProtocolId.ProtocolItems.Add(item);
                                                changed = true;
                                            }
                                        }
                                    }
                                }
                                else
                                {   //clear out all items from this protocol
                                    foreach (var itemId in currentProtocol.ProtocolItems)
                                    {
                                        if (newProtocolId.ProtocolItems == null) { newProtocolId.ProtocolItems = new List<ProtocolItemEntity>(); }
                                        newProtocolId.ProtocolItems.Add(new ProtocolItemEntity { Action = "delete", ProtocolItemId = itemId.ProtocolItemId });
                                        changed = true;
                                    }
                                }
                            }

                            //evaluate incoming items
                            if (currentProtocol.ProtocolItems != null)
                            {   if (protocolId.ProtocolItems != null)
                                {
                                    foreach (var itemId in protocolId.ProtocolItems)
                                    {
                                        if (!currentProtocol.ProtocolItems.Any(cus => (cus.ProtocolItemId == itemId.ProtocolItemId)))
                                        {   //not found, add it
                                            if (newProtocolId.ProtocolItems == null) { newProtocolId.ProtocolItems = new List<ProtocolItemEntity>(); }
                                            newProtocolId.ProtocolItems.Add(new ProtocolItemEntity { ProtocolItemId = itemId.ProtocolItemId, BillingReasonId = itemId.BillingReasonId, IsPayToClinic = itemId.IsPayToClinic, IsChargeToCustomer = itemId.IsChargeToCustomer });
                                            changed = true;
                                        }
                                        else
                                        {

                                            var item = protocolId.ProtocolItems.FirstOrDefault(t => t.ProtocolItemId == itemId.ProtocolItemId);
                                            if (item != null)
                                            {
                                                if (newProtocolId.ProtocolItems == null) { newProtocolId.ProtocolItems = new List<ProtocolItemEntity>(); }
                                                newProtocolId.ProtocolItems.Add(item);
                                                changed = true;
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {   //no items fount in current, add everything
                                newProtocolId.ProtocolItems = protocolId.ProtocolItems;
                                changed = true;
                            }

                            if (changed)
                            {
                                if (newAppointment.Protocols == null) { newAppointment.Protocols = new List<ProtocolEntity>(); }
                                newAppointment.Protocols.Add(newProtocolId);
                            }
                        }
                        else
                        {   //protocol not found, add it
                            if(newAppointment.Protocols == null) { newAppointment.Protocols = new List<ProtocolEntity>(); }
                            newAppointment.Protocols.Add(protocolId);
                        }
                    }
                }
                else
                {
                    //if the current doesn't have any assigned, add all the incoming
                    newAppointment.Protocols = appointment.Protocols;
                }
            }

            //delete LinkedAppointments
            if (currentAppointment.Value.Value.LinkedAppointments != null)
            {
                if (appointment.LinkedAppointments != null)
                {
                    foreach (var link in currentAppointment.Value.Value.LinkedAppointments)
                    {
                        if (!currentAppointment.Value.Value.LinkedAppointments.Any(cus => cus.LinkedAppointmentId == link.LinkedAppointmentId))
                        {
                            if (newAppointment.LinkedAppointments == null) { newAppointment.LinkedAppointments = new List<LinkEntity>(); }
                            newAppointment.LinkedAppointments.Add(new LinkEntity { LinkedAppointmentId = link.LinkedAppointmentId, Action = "DELETE" });
                        }
                    }
                }
                else
                {
                    foreach (var link in currentAppointment.Value.Value.LinkedAppointments)
                    {   //remove all
                        if (newAppointment.LinkedAppointments == null) { newAppointment.LinkedAppointments = new List<LinkEntity>(); }
                        newAppointment.LinkedAppointments.Add(new LinkEntity { LinkedAppointmentId = link.LinkedAppointmentId, Action = "DELETE" });
                    }
                }
            }
            //add flags
            if (appointment.LinkedAppointments != null)
            {
                if (currentAppointment.Value.Value.LinkedAppointments != null)
                {
                    foreach (var link in appointment.LinkedAppointments)
                    {
                        if (!currentAppointment.Value.Value.LinkedAppointments.Any(cus => cus.LinkedAppointmentId == link.LinkedAppointmentId))
                        {   //not found, add it
                            if (newAppointment.LinkedAppointments == null) { newAppointment.LinkedAppointments = new List<LinkEntity>(); }
                            newAppointment.LinkedAppointments.Add(new LinkEntity { LinkedAppointmentId = link.LinkedAppointmentId, LinkedReasonId = link.LinkedReasonId });
                        }
                        else
                        {   //did the isLinkRequiredValue value change?
                            var currentLink = currentAppointment.Value.Value.LinkedAppointments.FirstOrDefault(t => t.LinkedAppointmentId == link.LinkedAppointmentId);
                            if (currentLink != null)
                            {
                                if (currentLink.LinkedReasonId != link.LinkedReasonId)
                                {   //IsLinkRequiredValue has changed for this
                                    if (newAppointment.LinkedAppointments == null) { newAppointment.LinkedAppointments = new List<LinkEntity>(); }
                                    newAppointment.LinkedAppointments.Add(new LinkEntity { LinkedAppointmentId = link.LinkedAppointmentId, LinkedReasonId = link.LinkedReasonId });
                                }
                            }
                        }
                    }
                }
            }
            else
            {   //add all
                newAppointment.LinkedAppointments = appointment.LinkedAppointments;
            }

            /*
            //delete preferredDays
            if (currentAppointment.Value.Value.PreferredDays != null)
            {
                if (appointment.PreferredDays != null)
                {
                    foreach (var day in currentAppointment.Value.Value.PreferredDays)
                    {
                        if (!appointment.PreferredDays.Any(cus => cus.PreferredDay == day.PreferredDay))
                        {
                            if (newAppointment.PreferredDays == null) { newAppointment.PreferredDays = new List<PreferredDayEntity>(); }
                            newAppointment.PreferredDays.Add(new PreferredDayEntity { PreferredDay = day.PreferredDay, Action = "delete" });
                        }
                    }
                }
                else
                {
                    foreach (var day in currentAppointment.Value.Value.PreferredDays)
                    {   //remove all
                        if(newAppointment.PreferredDays == null) { newAppointment.PreferredDays = new List<PreferredDayEntity>(); }
                        newAppointment.PreferredDays.Add(new PreferredDayEntity { PreferredDay = day.PreferredDay, Action = "delete" });
                    }
                }
            }

            if (appointment.PreferredDays != null)
            {
                if (currentAppointment.Value.Value.PreferredDays != null)
                {
                    foreach (var preferredDay in appointment.PreferredDays)
                    {
                        if (!currentAppointment.Value.Value.PreferredDays.Any(cus => cus.PreferredDay == preferredDay.PreferredDay))
                        {   //add if not found
                            if (newAppointment.PreferredDays == null) { newAppointment.PreferredDays = new List<PreferredDayEntity>(); }
                            newAppointment.PreferredDays.Add(new PreferredDayEntity { PreferredDay = preferredDay.PreferredDay });
                        }
                    }
                }
                else
                {   //add all
                    newAppointment.PreferredDays = appointment.PreferredDays;
                }
            }
            */


            //Evaluate Preferred Times
            //delete preferredTimes
            if (currentAppointment.Value.Value.PreferredTimes != null)
            {
                if (appointment.PreferredTimes != null)
                {   //search for preferred times that are in the current but not incoming appointment
                    foreach (var time in currentAppointment.Value.Value.PreferredTimes)
                    {   
                        if (!appointment.PreferredTimes.Any(cus => cus.PreferredTimeId == time.PreferredTimeId))
                        {   //if not found, remove it since this is an update
                            if (newAppointment.PreferredTimes == null) { newAppointment.PreferredTimes = new List<PreferredTimeEntity>(); }
                            newAppointment.PreferredTimes.Add(new PreferredTimeEntity { PreferredTimeId = time.PreferredTimeId, Action = "delete", IsEnabled = false, ModifiedBy = appointment.ModifiedBy, ModifiedDatetime = appointment.ModifiedDatetime});
                        }
                    }
                }
                else
                {   //incoming appointment has no preferred times but the current does, so remove all
                    foreach (var time in currentAppointment.Value.Value.PreferredTimes)
                    {   //remove all times
                        if (newAppointment.PreferredTimes == null) { newAppointment.PreferredTimes = new List<PreferredTimeEntity>(); }
                        newAppointment.PreferredTimes.Add(new PreferredTimeEntity { PreferredTimeId = time.PreferredTimeId, Action = "delete", IsEnabled = false, ModifiedBy = appointment.ModifiedBy, ModifiedDatetime = appointment.ModifiedDatetime });
                    }
                }
            }

            //Evaluate changes to Preferred Times
            if (appointment.PreferredTimes != null)
            {   //if the current preferred times is null, add all, else evaluate
                if (currentAppointment.Value.Value.PreferredTimes != null)
                {   //look at each for changes and additions
                    foreach (var preferredTime in appointment.PreferredTimes)
                    {
                        //get the current time matching the incoming
                        var currentTime = currentAppointment.Value.Value.PreferredTimes.FirstOrDefault(x => x.PreferredTimeId == preferredTime.PreferredTimeId);
                        //couldn't find a match, so add it
                        if (currentTime == null)
                        {
                            if(newAppointment.PreferredTimes == null) { newAppointment.PreferredTimes= new List<PreferredTimeEntity>(); }
                            newAppointment.PreferredTimes.Add(new PreferredTimeEntity {   
                                                PreferredTimeId = preferredTime.PreferredTimeId,
                                                StartTime = preferredTime.StartTime,
                                                EndTime= preferredTime.EndTime,
                                                PreferredDays= preferredTime?.PreferredDays?.Select(x => new PreferredDayEntity() { Day = x.Day}).ToList(),
                                                IsEnabled= true,
                                                ModifiedBy= preferredTime?.ModifiedBy,
                                                ModifiedDatetime= preferredTime?.ModifiedDatetime,

                            });
                        }
                        else
                        {
                            //found a match, evaluate it for changes
                            bool timeChanged = false;
                            var newPreferredTime = new PreferredTimeEntity();
                            newPreferredTime.PreferredTimeId= preferredTime.PreferredTimeId;
                            newPreferredTime.IsEnabled = true;
                            newPreferredTime.ModifiedDatetime= appointment.ModifiedDatetime;
                            newPreferredTime.ModifiedDatetime = appointment.ModifiedDatetime;


                            if (currentTime.StartTime != preferredTime.StartTime)
                            {
                                newPreferredTime.StartTime = preferredTime.StartTime;
                                timeChanged = true;
                            }

                            if (currentTime.EndTime != preferredTime.EndTime)
                            {
                                newPreferredTime.EndTime= preferredTime.EndTime;
                                timeChanged = true;
                            }

                            //evaluate days
                            //delete days
                            if (currentTime.PreferredDays != null)
                            {
                                if (preferredTime.PreferredDays != null)
                                {
                                    if (preferredTime.PreferredDays != null)
                                    {
                                        //evaluate each day to see if it should be removed
                                        foreach (var currentDay in currentTime.PreferredDays)
                                        {
                                            //if the currentDay doesn't exist in the incoming, remove it
                                            if (!preferredTime.PreferredDays.Any(cus => cus.Day == currentDay.Day))
                                            {
                                                if (newPreferredTime.PreferredDays == null) { newPreferredTime.PreferredDays = new List<PreferredDayEntity>(); };
                                                newPreferredTime.PreferredDays.Add(new PreferredDayEntity() { Action = "delete", Day = currentDay.Day });
                                                timeChanged = true;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    //incoming is empty and current is not empty
                                    //remove all days
                                    newPreferredTime.PreferredDays = currentTime.PreferredDays.Select(x => new PreferredDayEntity() { Action = "delete", Day = x.Day }).ToList();
                                    timeChanged = true;
                                }
                            }

                            if (currentTime.PreferredDays != null)
                            {
                                if (preferredTime.PreferredDays != null)
                                {
                                    //see if you need to add a day
                                    //if the currentDay doesn't exist in the incoming, remove it
                                    foreach (var incomingDay in preferredTime.PreferredDays)
                                    {
                                        if (!currentTime.PreferredDays.Any(cus => cus.Day == incomingDay.Day))
                                        {
                                            //incoming day doesn't exist in the current days
                                            if (newPreferredTime.PreferredDays == null) { newPreferredTime.PreferredDays = new List<PreferredDayEntity>(); };
                                            newPreferredTime.PreferredDays.Add(new PreferredDayEntity() { Day = incomingDay.Day });
                                            timeChanged = true;
                                        }
                                    }
                                }

                            }
                            else
                            {
                                if (preferredTime.PreferredDays != null)
                                {
                                    //currentTime has no days, but incoming that matched this does, so add all days
                                    newPreferredTime.PreferredDays = preferredTime.PreferredDays;
                                    timeChanged = true;
                                }
                            }

                            if (timeChanged)
                            {
                                if (newAppointment.PreferredTimes == null) { newAppointment.PreferredTimes = new List<PreferredTimeEntity>(); }
                                newAppointment.PreferredTimes.Add(newPreferredTime);
                            }
                        }
                    }
                }
                else
                {
                    //add all preferred times
                    newAppointment.PreferredTimes = appointment.PreferredTimes;
                }
            }

            //delete flags
            if (currentAppointment.Value.Value.Flags != null)
            {
                if (appointment.Flags != null)
                {
                    foreach (var flagId in currentAppointment.Value.Value.Flags)
                    {
                        if (!currentAppointment.Value.Value.Flags.Any(cus => cus.FlagId == flagId.FlagId))
                        {
                            if (newAppointment.Flags == null){newAppointment.Flags = new List<FlagEntity>();}
                            newAppointment.Flags.Add(new FlagEntity { FlagId = flagId.FlagId, Action = "delete" });
                        }
                    }
                }
                else
                {
                    foreach (var flagId in currentAppointment.Value.Value.Flags)
                    {   //remove all
                        if (newAppointment.Flags == null) { newAppointment.Flags = new List<FlagEntity>(); }
                        newAppointment.Flags.Add(new FlagEntity { FlagId = flagId.FlagId, Action = "delete" });
                    }
                }
            }
            //add flags
            if (appointment.Flags != null)
            {
                if (currentAppointment.Value.Value.Flags != null)
                {
                    foreach (var flagId in appointment.Flags)
                    {
                        if (!currentAppointment.Value.Value.Flags.Any(cus => cus.FlagId == flagId.FlagId))
                        {   //not found, add it
                            if (newAppointment.Flags == null) { newAppointment.Flags = new List<FlagEntity>(); }
                            newAppointment.Flags.Add(new FlagEntity { FlagId = flagId.FlagId, IsFlagValue = flagId.IsFlagValue });
                        }
                        else
                        {   //did the isFlagValue value change?
                            var flag = currentAppointment.Value.Value.Flags.FirstOrDefault(t => t.FlagId == flagId.FlagId);
                            if (flag != null)
                            {
                                if (flag.IsFlagValue != flagId.IsFlagValue)
                                {   //IsFlagValue has changed for this
                                    if (newAppointment.Flags == null) { newAppointment.Flags = new List<FlagEntity>(); }
                                    newAppointment.Flags.Add(new FlagEntity { FlagId = flagId.FlagId, IsFlagValue = flagId.IsFlagValue });
                                }
                            }
                        }
                    }
                }
            }
            else
            {   //add all
                newAppointment.Flags = appointment.Flags;
            }


            //delete medicalNoteIds
            if (currentAppointment.Value.Value.MedicalNotes != null)
            {
                if (appointment.MedicalNotes != null)
                {
                    foreach (var medicalNoteId in currentAppointment.Value.Value.MedicalNotes)
                    {
                        if (!currentAppointment.Value.Value.MedicalNotes.Any(cus => cus.MedicalNoteId == medicalNoteId.MedicalNoteId))
                        {
                            if(newAppointment.MedicalNotes == null) { newAppointment.MedicalNotes = new List<MedicalNoteEntity>(); }
                            newAppointment.MedicalNotes.Add(new MedicalNoteEntity { MedicalNoteId = medicalNoteId.MedicalNoteId, Action = "delete" });
                        }
                    }
                }
                else
                {
                    foreach (var medicalNoteId in currentAppointment.Value.Value.MedicalNotes)
                    {   //remove all
                        if (newAppointment.MedicalNotes == null) { newAppointment.MedicalNotes = new List<MedicalNoteEntity>(); }
                        newAppointment.MedicalNotes.Add(new MedicalNoteEntity { MedicalNoteId = medicalNoteId.MedicalNoteId, Action = "delete" });
                    }
                }
            }
            //add medicalNoteIds
            if (appointment.MedicalNotes != null)
            {
                if (currentAppointment.Value.Value.MedicalNotes != null)
                {   //add if not found
                    foreach (var medicalNoteId in appointment.MedicalNotes)
                    {
                        if (!currentAppointment.Value.Value.MedicalNotes.Any(cus => cus.MedicalNoteId == medicalNoteId.MedicalNoteId))
                        {
                            newAppointment.MedicalNotes?.Add(new MedicalNoteEntity { MedicalNoteId = medicalNoteId.MedicalNoteId });
                        }
                    }
                }
                else
                {
                    newAppointment.MedicalNotes = appointment.MedicalNotes;
                }
            }
            
            return await PatchUpdateAsync(newAppointment,"PUT");
            
        }
        catch (Exception ex)
        {
            //ToDo: Log

            _db.RollbackTransaction();

            throw new Exception(ex.Message, ex);
        }
    }

    #endregion Commands

    #region Queries

    public async Task<Result<Maybe<AppointmentsEntity>>> GetAllAsync(string queryText, string activeState, int pageSize, int pageOffset, string queryEmployeeId, string queryProviderId, int primaryStatus, int authorizationNumber, string[] employeeIds, string[] appointmentIds, DateTime appointmentStartDate, DateTime appointmentEndDate)
    {
        try
        {
            List<AppointmentModel> appointmentResponse = new List<AppointmentModel>();

            string queryFilter = string.Empty;
            string query = string.Empty;

            if (!string.IsNullOrEmpty(queryEmployeeId))
            {
                query = $"{query} AND ( EmployeeId = @QueryByEmployeeId )";
            }

            if (!string.IsNullOrEmpty(queryProviderId))
            {
                query = $"{query} AND ( ProviderId = @QueryByProviderId )";
            }
            //use a filter freetext string, if this is empty, everything is returned
            if (!string.IsNullOrWhiteSpace(queryText))
            {
                query = $"{query} AND (AppointmentId LIKE concat('%',@FreeText,'%'))";
            }

            if(primaryStatus != 0)
            {
                query = $"{query} AND (PrimaryStatus = @PrimaryStatus )";
            }

            if (authorizationNumber != 0)
            {
                query = $"{query} AND (AuthorizationNumber = @AuthorizationNumber )";
            }

            string employeeIdsQuery = string.Empty;
            if (employeeIds != null)
            {   
                if(employeeIds.Count() > 0)
                {
                    employeeIdsQuery = string.Join(",", employeeIds.Select(x => string.Format("'{0}'", x)).ToList());
                    query = $"{query} AND ( EmployeeId IN ({employeeIdsQuery}) )";
                }
            }

            string appointmentIdsQuery = string.Empty;
            if (appointmentIds != null)
            {
                if (appointmentIds.Count() > 0)
                {
                    appointmentIdsQuery = string.Join(",", appointmentIds.Select(x => string.Format("'{0}'", x)).ToList());
                    query = $"{query} AND ( AppointmentId IN ({appointmentIdsQuery}) )";
                }
            }

            if (appointmentStartDate != new DateTime() &&  appointmentStartDate != DateTime.MinValue)
            {
                query = $"{query} AND ( DateTimeOfVisit >= @StartDate)";
            }

            if (appointmentEndDate != new DateTime() && appointmentEndDate != DateTime.MinValue)
            {
                query = $"{query} AND ( DateTimeOfVisit <= @EndDate )";
            }

            //include the disabled records
            //make sure you test this
            queryFilter = string.Format(@"FROM Appointments WHERE (
                                    (@IsEnabled = 'enabled' AND IsEnabled = TRUE) OR
                                    (@IsEnabled = 'disabled' AND IsEnabled = FALSE) OR
                                    (@IsEnabled = 'all')) {0} ", query);


            //get the count
            //set the date format to be the same as C#
            string sql = string.Format(@" 

                              SELECT AppointmentId as Id
                                    ,EmployeeId
                                    ,RequesterEmployeeId
                                    ,SchedulerEmployeeId
                                    ,DOTId
                                    ,AuthorizationNumber
                                    ,IsProviderAuthorization
                                    ,IsEmployerAuthorization
                                    ,VisitReasonId
                                    ,IsLinkRequired
                                    ,ProviderId
                                    ,DATE_FORMAT(DateTimeOfVisit, '%Y-%m-%dT%H:%m:%s') AS DateTimeOfVisit
                                    ,ExpectedDuration
                                    ,PrimaryStatus
                                    ,SecondaryStatus
                                    ,TertiaryStatus
                                    ,IsWalkin
                                    ,PONumber 
                                    ,CostCenter
                                    ,ContractNumber
                                    ,ProjectNumber
                                    ,Authorizer
	                                ,IsEnabled
	                                ,ModifiedBy
	                                ,DATE_FORMAT(ModifiedDatetime, '%Y-%m-%dT%H:%m:%s') AS ModifiedDatetime
                                    {0}
                              ORDER BY AppointmentId DESC LIMIT {1} OFFSET {2};", queryFilter, pageSize, pageOffset);
            var result = (List<AppointmentModel>)await _db.QueryAsync<AppointmentModel>(sql,
               new
               {
                   FreeText = queryText,
                   IsEnabled = activeState,
                   QueryByEmployeeId = queryEmployeeId,
                   QueryByProviderId = queryProviderId,
                   Version = "1",
                   PrimaryStatus= primaryStatus,
                   AuthorizationNumber = authorizationNumber,
                   EmployeeIds = employeeIdsQuery,
                   AppointmentIds = appointmentIdsQuery,
                   StartDate = appointmentStartDate,
                   EndDate = appointmentEndDate
               });

            AppointmentsEntity appointmentsEntity = new AppointmentsEntity();
            if (result.Any() && result.Count == pageSize)
            {
                appointmentsEntity.HasMoreRecords = true;
                result.RemoveAt(result.Count - 1);
            }
            else
            {
                appointmentsEntity.HasMoreRecords = false;
            }
            appointmentsEntity.Data = result.ToAppointments();
            return Result.Success(Maybe<AppointmentsEntity>.From(appointmentsEntity));
        }
        catch (Exception ex)
        {
            //ToDo: Log

            throw new Exception(ex.Message, ex);
        }
    }
    public async Task<Result<Maybe<AppointmentEntity>>> GetbyIdAsync(string id)
    {
        try
        {
            AppointmentEntity appointmentEntity = new AppointmentEntity();

            string sql = @"SELECT    AppointmentId AS Id
	                                ,EmployeeId
                                    ,RequesterEmployeeId
                                    ,SchedulerEmployeeId
                                    ,DOTId
                                    ,AuthorizationNumber
                                    ,IsProviderAuthorization
                                    ,IsEmployerAuthorization
                                    ,VisitReasonId
                                    ,IsLinkRequired
                                    ,ProviderId
                                    ,DATE_FORMAT(DateTimeOfVisit, '%Y-%m-%dT%H:%m:%s') AS DateTimeOfVisit
                                    ,ExpectedDuration
                                    ,PrimaryStatus
                                    ,SecondaryStatus
                                    ,TertiaryStatus
                                    ,IsWalkIn
                                    ,PONumber 
                                    ,CostCenter
                                    ,ContractNumber
                                    ,ProjectNumber
                                    ,Authorizer
                                    ,IsEnabled
                                    ,ModifiedBy
                                    ,DATE_FORMAT(ModifiedDatetime, '%Y-%m-%dT%H:%m:%s') AS ModifiedDatetime
                                FROM Appointments
                                WHERE AppointmentId = @AppointmentId AND IsEnabled = @IsEnabled ;";
            var appointmentdata = (List<GetAppointmentResponseModel>)await _db.QueryAsync<GetAppointmentResponseModel>(sql, new { AppointmentId = id, IsEnabled = true });
            var appointment = appointmentdata.Count > 0 ? appointmentdata[0] : null;
            if (appointment != null && appointment.Id != null)
            {
                string protocolQuery = @"SELECT ProtocolId from Appointment_Protocols 
                                                    WHERE AppointmentId = @AppointmentId;";
                var protocolData = (List<ProtocolModel>)await _db.QueryAsync<ProtocolModel>(protocolQuery, new { AppointmentId = id });

                string protocolItemSql = @"SELECT ProtocolId, 
                                                   ProtocolItemId,
                                                   BillingReasonId,
                                                   IsPayToClinic,
                                                   IsChargeToCustomer
                                            from Appointment_ProtocolItems 
                                            WHERE AppointmentId = @AppointmentId ;";
                var protocolItems = (List<ProtocolItemModel>)await _db.QueryAsync<ProtocolItemModel>(protocolItemSql, new { AppointmentId = id});

                string linkSql = @"SELECT AppointmentId, LinkedAppointmentId, LinkedReasonId
                                      FROM Appointment_Links
                                      WHERE AppointmentId = @AppointmentId ;";                                
 
                var links = (List<LinkModel>)await _db.QueryAsync<LinkModel>(linkSql, new { AppointmentId = id });

                string prefferedDaySql = @"SELECT PreferredTimeId, Day from Appointment_PreferredDays WHERE AppointmentId = @AppointmentId;";
                var prefferedDays = (List<PreferredDayModel>)await _db.QueryAsync<PreferredDayModel>(prefferedDaySql, new { AppointmentId = id});

                string PreferredTimeSql = @"SELECT PreferredTimeId, DATE_FORMAT(StartTime, '%T' ) as StartTime, DATE_FORMAT(EndTime, '%T' ) as EndTime, IsEnabled, ModifiedBy, ModifiedDatetime from Appointment_PreferredTimes WHERE AppointmentId = @AppointmentId and IsEnabled = true;";
                var preferredTimes = (List<PreferredTimeModel>)await _db.QueryAsync<PreferredTimeModel>(PreferredTimeSql, new { AppointmentId = id });
                

                string flagSql = @"SELECT FlagId, IsFlagValue from Appointment_Flags WHERE AppointmentId = @AppointmentId;";

                var flags = (List<FlagModel>)await _db.QueryAsync<FlagModel>(flagSql, new { AppointmentId = id});

                string medicalNoteSql = @"SELECT MedicalNoteId FROM Appointment_MedicalNotes WHERE AppointmentId = @AppointmentId;"; 

                var medicalNotes = (List<MedicalNoteModel>)await _db.QueryAsync<MedicalNoteModel>(medicalNoteSql, new { AppointmentId = id });

                appointmentEntity = appointment.ToAppointment();
                appointmentEntity.Protocols = protocolData.ToProtocolsEntity(protocolItems);
                appointmentEntity.LinkedAppointments = links.ToLinksEntity();
                appointmentEntity.PreferredTimes = preferredTimes.ToPreferredTimesEntity(prefferedDays);
                appointmentEntity.Flags = flags.ToFlagsEntity();
                appointmentEntity.MedicalNotes = medicalNotes.ToMedicalNotesEntity();

            }
            else
            {
                return Result.Success(Maybe<AppointmentEntity>.None);
            }
            return Result.Success(Maybe<AppointmentEntity>.From(appointmentEntity));
        }
        catch (Exception ex)
        {
            _logger.LogError("An error occurred", ex);
            throw;
        }
    }


    public async Task<Result<int>> GetAuthorizationNumberAsync()
    {
        try
        {
            string sql = @"select max(`AuthorizationNumber`) as AuthorizatoinNumber from `Appointments`;";
            //hit the database and make sure the record is enabled
            var result = await _db.ExecuteScalarAsync<int>(sql);

            return result + 1;

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message, ex);
        }
    }

    #endregion Queries

}
