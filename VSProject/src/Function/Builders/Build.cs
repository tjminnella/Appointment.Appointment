using System.Globalization;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Function.Dtos;

namespace WorkCare.Appointment.Function.Builders;

public static class Build
{
    #region Build-Entity

    public static Domain.Entities.AppointmentEntity BuildEntity(this AppointmentDto dto)
    {
        List<ProtocolEntity> protocols = new List<ProtocolEntity>();
        if (dto.Protocols != null)
        {
            foreach (var protocol in dto.Protocols)
            {
                var protocolIdEntity = new ProtocolEntity();
                protocolIdEntity.ProtocolId = protocol.ProtocolId;
                if (protocol.ProtocolItems != null)
                {
                    var ProtocolItems = protocol.ProtocolItems.Select(f => new ProtocolItemEntity()
                    {   
                        Action = f.Action,
                        ProtocolItemId = f.ProtocolItemId,
                        BillingReasonId=f.BillingReasonId,
                        IsPayToClinic = f.IsPayToClinic,
                        IsChargeToCustomer = f.IsChargeToCustomer
                    }
                    ).ToList();

                    protocolIdEntity.ProtocolItems = ProtocolItems;
                }
                protocols.Add(protocolIdEntity);
            }
        }

        List<LinkEntity> links = new List<LinkEntity>();
        if (dto.LinkedAppointments != null)
        {
            links = dto.LinkedAppointments.Select(f => new LinkEntity()
            {
                Action = f.Action,
                LinkedAppointmentId = f.LinkedAppointmentId,
                LinkedReasonId = f.LinkedReasonId
            }).ToList();
        }

        List<PreferredTimeEntity> preferredTimes = new List<PreferredTimeEntity>();
        if(dto.PreferredTimes != null)
        {
            preferredTimes = dto.PreferredTimes.Select(f => new PreferredTimeEntity()
            {
                Action = f.Action,
                PreferredTimeId = f.PreferredTimeId,
                StartTime = f.StartTime,
                EndTime= f.EndTime,
                PreferredDays= f.PreferredDays?.Select(x => new PreferredDayEntity() { Action = x.Action, Day = x.Day }).ToList(),
                IsEnabled= f.IsEnabled,
                ModifiedBy= f.ModifiedBy,
                ModifiedDatetime= f.ModifiedDatetime
            }).ToList();
        }

        List<FlagEntity> flagIds = new List<FlagEntity>();
        if (dto.Flags != null)
        {
            flagIds = dto.Flags.Select(f => new FlagEntity()
            {
                Action = f.Action,
                FlagId = f.FlagId,
                IsFlagValue = f.IsFlagValue
            }).ToList();
        }

        List<MedicalNoteEntity> medicalNoteIds = new List<MedicalNoteEntity>();
        if (dto.MedicalNotes != null)
        {
            medicalNoteIds = dto.MedicalNotes.Select(f => new MedicalNoteEntity()
            { 
                MedicalNoteId = f.MedicalNoteId
            }).ToList();
        }

        var appointment = new AppointmentEntity()
        {
            Id = dto.Id,
            EmployeeId = dto.EmployeeId,
            RequesterEmployeeId = dto.RequesterEmployeeId,
            SchedulerEmployeeId = dto.SchedulerEmployeeId,
            DOTId = dto.DOTId,
            AuthorizationNumber= dto.AuthorizationNumber,
            IsProviderAuthorization = dto.IsProviderAuthorization,
            IsEmployerAuthorization= dto.IsEmployerAuthorization,
            VisitReasonId = dto.VisitReasonId,
            Protocols = protocols,
            IsLinkRequired= dto.IsLinkRequired,
            LinkedAppointments= links,
            ProviderId = dto.ProviderId,
            PreferredTimes = preferredTimes,
            DateTimeOfVisit = dto.DateTimeOfVisit,
            ExpectedDuration = dto.ExpectedDuration,
            PrimaryStatus = dto.PrimaryStatus,
            SecondaryStatus = dto.SecondaryStatus,
            TertiaryStatus = dto.TertiaryStatus,
            Flags = flagIds,
            IsWalkIn = dto.IsWalkIn,
            PONumber = dto.PONumber,
            CostCenter = dto.CostCenter,
            ContractNumber = dto.ContractNumber,
            ProjectNumber = dto.ProjectNumber,
            Authorizer = dto.Authorizer,
            MedicalNotes = medicalNoteIds,
            IsEnabled = dto.IsEnabled,
            ModifiedBy = dto.ModifiedBy,
            ModifiedDatetime = dto.ModifiedDatetime
        };
        
        return appointment;
    }

    public static BaseEntity BuildEntity(this string id, string? userId)
    {
        return new BaseEntity()
        {
            Id = id,
            ModifiedBy = userId,
        };
    }

    #endregion Build-Entity

    #region Build-Dto

    public static AppointmentDto BuildDto(this Domain.Entities.AppointmentEntity appointment)
    {
        List<ProtocolDto> protocols = new List<ProtocolDto>();
        if (appointment.Protocols != null)
        {
            foreach (var protocol in appointment.Protocols)
            {
                var protocolIdDto = new ProtocolDto();
                protocolIdDto.ProtocolId = protocol.ProtocolId == null ? "" : protocol.ProtocolId;
                if (protocol.ProtocolItems != null)
                {
                    var ProtocolItems = protocol.ProtocolItems.Select(f => new ProtocolItemDto()
                    {
                        ProtocolItemId = f.ProtocolItemId,
                        BillingReasonId=f.BillingReasonId,
                        IsPayToClinic = f.IsPayToClinic,
                        IsChargeToCustomer = f.IsChargeToCustomer
                    }
                    ).ToList();

                    protocolIdDto.ProtocolItems = ProtocolItems;
                }
                protocols.Add(protocolIdDto);
            }
        }

        List<LinkDto> links = new List<LinkDto>();
        if (appointment.LinkedAppointments != null)
        {
            links = appointment.LinkedAppointments.Select(f => new LinkDto()
            {
               LinkedAppointmentId= f.LinkedAppointmentId,
               LinkedReasonId= f.LinkedReasonId
            }).ToList();
        }

        /*List<PreferredDayDto> preferredDays = new List<PreferredDayDto>();
        if (appointment.PreferredDays != null)
        {
            preferredDays = appointment.PreferredDays.Select(f => new PreferredDayDto()
            {
                PreferredDay = f.PreferredDay
            }).ToList();
        }*/

        List<PreferredTimeDto> preferredTimes = new List<PreferredTimeDto>();
        if (appointment.PreferredTimes != null)
        {
            preferredTimes = appointment.PreferredTimes.Select(f => new PreferredTimeDto()
            {
                Action= f.Action,
                PreferredTimeId = f.PreferredTimeId,
                StartTime= f.StartTime,
                EndTime= f.EndTime,
                PreferredDays = f.PreferredDays?.Select(x=> new PreferredDayDto() { Action = x.Action, Day = x.Day}).ToList(),
                IsEnabled= f.IsEnabled,
                ModifiedBy= f.ModifiedBy,
                ModifiedDatetime= f.ModifiedDatetime
            }).ToList();
        }

        List<FlagDto> flagIds = new List<FlagDto>();
        if (appointment.Flags != null)
        {
            flagIds = appointment.Flags.Select(f => new FlagDto()
            {
                FlagId = f.FlagId,
                IsFlagValue = f.IsFlagValue
            }).ToList();
        }

        List<MedicalNoteDto> medicalNoteIds = new List<MedicalNoteDto>();
        if (appointment.MedicalNotes != null)
        {
            medicalNoteIds = appointment.MedicalNotes.Select(f => new MedicalNoteDto()
            {
                MedicalNoteId = f.MedicalNoteId
            }).ToList();
        }

        return new AppointmentDto()
        {
            Id = appointment.Id,
            EmployeeId = appointment.EmployeeId,
            RequesterEmployeeId = appointment.RequesterEmployeeId,
            SchedulerEmployeeId = appointment.SchedulerEmployeeId,
            DOTId = appointment.DOTId,
            AuthorizationNumber= appointment.AuthorizationNumber,
            IsProviderAuthorization = appointment.IsProviderAuthorization,
            IsEmployerAuthorization= appointment.IsEmployerAuthorization,
            VisitReasonId = appointment.VisitReasonId,
            Protocols = protocols,
            IsLinkRequired= appointment.IsLinkRequired,
            LinkedAppointments = links,
            ProviderId = appointment.ProviderId,
            PreferredTimes = preferredTimes,
            DateTimeOfVisit = appointment.DateTimeOfVisit,
            ExpectedDuration = appointment.ExpectedDuration,
            PrimaryStatus = appointment.PrimaryStatus,
            SecondaryStatus = appointment.SecondaryStatus,
            TertiaryStatus = appointment.TertiaryStatus,
            Flags = flagIds,
            IsWalkIn = appointment.IsWalkIn,
            PONumber = appointment.PONumber,
            CostCenter = appointment.CostCenter,
            ContractNumber = appointment.ContractNumber,
            ProjectNumber = appointment.ProjectNumber,
            Authorizer = appointment.Authorizer,
            MedicalNotes = medicalNoteIds,
            IsEnabled = appointment.IsEnabled,
            ModifiedBy = appointment.ModifiedBy,
            ModifiedDatetime = appointment.ModifiedDatetime
        };
    }
    
    public static AppointmentsDto BuildDto(this AppointmentsEntity appointment)
    {
        var appointmentDto = new AppointmentsDto();

        appointmentDto.HasMoreRecords = appointment.HasMoreRecords;
       
        appointmentDto.Appointment = appointment.Data.Select(x => new AppointmentDto()
        {
            Id = x.Id,
            EmployeeId = x.EmployeeId,
            RequesterEmployeeId = x.RequesterEmployeeId,
            SchedulerEmployeeId = x.SchedulerEmployeeId,
            DOTId = x.DOTId,
            AuthorizationNumber= x.AuthorizationNumber,
            IsProviderAuthorization= x.IsProviderAuthorization,
            IsEmployerAuthorization= x.IsEmployerAuthorization,
            VisitReasonId = x.VisitReasonId,
            IsLinkRequired= x.IsLinkRequired,
            ProviderId = x.ProviderId,
            DateTimeOfVisit = x.DateTimeOfVisit,
            ExpectedDuration = x.ExpectedDuration,
            PrimaryStatus = x.PrimaryStatus,
            SecondaryStatus = x.SecondaryStatus,
            TertiaryStatus = x.TertiaryStatus,
            IsWalkIn = x.IsWalkIn,
            PONumber = x.PONumber,
            CostCenter = x.CostCenter,
            ContractNumber = x.ContractNumber,
            ProjectNumber = x.ProjectNumber,
            Authorizer = x.Authorizer,
            IsEnabled = x.IsEnabled,
            ModifiedBy = x.ModifiedBy,
            ModifiedDatetime = x.ModifiedDatetime

        }).ToList();

        return appointmentDto;
    }
    
    #endregion Build-Dto

}