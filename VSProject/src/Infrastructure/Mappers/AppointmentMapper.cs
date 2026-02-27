using CSharpFunctionalExtensions;
using System.Reflection;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Infrastructure.Model;
using static Dapper.SqlMapper;

namespace WorkCare.Appointment.Infrastructure.Mappers
{
    public static class ModelMapper
    {
        #region Entity->Model

        /// <summary>
        /// This extension method map Appointment entity to AppointmentModel
        /// This mapper can use for POST, PUT and PATCH operation
        /// </summary>
        /// <param name="appointment"></param>
        /// <returns></returns>
        public static AppointmentModel ToAppointmentModel(this Domain.Entities.AppointmentEntity entity)
        {
            return new AppointmentModel
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                RequesterEmployeeId = entity.RequesterEmployeeId,
                SchedulerEmployeeId = entity.SchedulerEmployeeId,
                DOTId = entity.DOTId,
                AuthorizationNumber= entity.AuthorizationNumber,
                IsProviderAuthorization = entity.IsProviderAuthorization,
                IsEmployerAuthorization = entity.IsEmployerAuthorization,
                VisitReasonId = entity.VisitReasonId,
                ProviderId = entity.ProviderId,
                IsLinkRequired= entity.IsLinkRequired,
                DateTimeOfVisit = entity.DateTimeOfVisit,
                ExpectedDuration = entity.ExpectedDuration,
                PrimaryStatus = entity.PrimaryStatus,
                SecondaryStatus = entity.SecondaryStatus,
                TertiaryStatus = entity.TertiaryStatus,
                IsWalkIn = entity.IsWalkIn,
                PONumber = entity.PONumber,
                CostCenter = entity.CostCenter,
                ContractNumber = entity.ContractNumber,
                ProjectNumber = entity.ProjectNumber,
                Authorizer = entity.Authorizer,
                IsEnabled = Convert.ToBoolean(entity.IsEnabled),
                ModifiedBy = entity.ModifiedBy,
                ModifiedDatetime = entity.ModifiedDatetime

            };
        }

        public static ProtocolModel ToProtocolModel(this Domain.Entities.ProtocolEntity entity, string? appointmentId)
        {
            return new ProtocolModel { Action = entity.Action, ProtocolId = entity.ProtocolId, AppointmentId = appointmentId };
        }

        public static List<ProtocolModel> ToProtocolsModel(this Domain.Entities.AppointmentEntity entity)
        {
            var protocolIdModels = new List<ProtocolModel>();
            if (entity.Protocols != null)
            {
                protocolIdModels = entity.Protocols.Select(f => new ProtocolModel
                {   Action = f.Action,
                    AppointmentId = entity.Id,
                    ProtocolId = f.ProtocolId
                }).ToList();
            }
            return protocolIdModels;
        }
        public static List<ProtocolItemModel> ToProtocolItemsModel(this Domain.Entities.AppointmentEntity entity)
        {
            var itemIdModels = new List<ProtocolItemModel>();
            if (entity.Protocols != null)
            {
                foreach (var protocolId in entity.Protocols)
                {
                    if (protocolId.ProtocolItems != null)
                    {
                        foreach (var itemIdEntity in protocolId.ProtocolItems)
                        {
                            var itemidModel = new ProtocolItemModel()
                            {
                                Action = itemIdEntity.Action,
                                AppointmentId = entity.Id,
                                ProtocolId = protocolId.ProtocolId,
                                ProtocolItemId = itemIdEntity.ProtocolItemId,
                                BillingReasonId=itemIdEntity.BillingReasonId,
                                IsPayToClinic = itemIdEntity.IsPayToClinic,
                                IsChargeToCustomer = itemIdEntity.IsChargeToCustomer
                            };
                            itemIdModels.Add(itemidModel);
                        }
                    }
                }
            }
            return itemIdModels;
        }

        public static ProtocolItemModel ToProtocolItemModel(this Domain.Entities.ProtocolItemEntity entity, string? appointmentId, string? protocolId)
        {
            return new ProtocolItemModel
            {
                Action = entity.Action,
                AppointmentId = appointmentId,
                ProtocolId = protocolId,
                ProtocolItemId = entity.ProtocolItemId,
                BillingReasonId = entity.BillingReasonId,
                IsPayToClinic = entity.IsPayToClinic,
                IsChargeToCustomer = entity.IsChargeToCustomer
            };
        }


        public static List<LinkModel> ToAppointmentLinkModel(this Domain.Entities.AppointmentEntity entity)
        {
            var appointmentLinks = new List<LinkModel>();
            if (entity.LinkedAppointments != null)
            {
                appointmentLinks = entity.LinkedAppointments.Select(f => new LinkModel
                {
                    Action = f.Action,
                    AppointmentId = entity.Id,
                    LinkedAppointmentId = f.LinkedAppointmentId,
                    LinkedReasonId= f.LinkedReasonId
                }).ToList();
            }
            return appointmentLinks;
        }

        public static LinkModel ToLinkedModel(this Domain.Entities.LinkEntity entity, string? appointmentId)
        {
            return new LinkModel
            {
                Action = entity.Action,
                AppointmentId = appointmentId,
                LinkedAppointmentId = entity.LinkedAppointmentId,
                LinkedReasonId = entity.LinkedReasonId,
            };
        }


        public static PreferredDayModel ToPreferredDayModel(this Domain.Entities.PreferredDayEntity entity, string? appointmentId, string? preferredTimeId)
        {
            return new PreferredDayModel {
                    AppointmentId = appointmentId, 
                    PreferredTimeId = preferredTimeId,
                    Day = entity.Day 
            };
            
        }

        public static List<PreferredDayModel> ToPreferredDaysModel(this Domain.Entities.AppointmentEntity entity)
        {
            var preferredDayModels = new List<PreferredDayModel>();

            if (entity.PreferredTimes != null) {
                foreach (var time in entity.PreferredTimes)
                {
                    if (time.PreferredDays != null)
                    {
                        var days = time.PreferredDays.Select(x => new PreferredDayModel() { Action = x.Action, AppointmentId = entity.Id, PreferredTimeId = time.PreferredTimeId, Day = x.Day }).ToList();
                        preferredDayModels.AddRange(days);
                    }
                }
            }

            
            return preferredDayModels;
        }

        public static PreferredTimeModel ToPreferredTimeModel(this Domain.Entities.PreferredTimeEntity entity, string? appointmentId)
        {
            return new PreferredTimeModel 
            {   Action = entity.Action, 
                AppointmentId = appointmentId, 
                PreferredTimeId = entity.PreferredTimeId, 
                StartTime = entity.StartTime,
                EndTime= entity.EndTime,
                IsEnabled= entity.IsEnabled,
                ModifiedBy= entity.ModifiedBy,
                ModifiedDatetime= entity.ModifiedDatetime
            };
        }

            public static List<PreferredTimeModel> ToPreferredTimesModel(this Domain.Entities.AppointmentEntity entity)
        {
            var preferredTimeModel = new List<PreferredTimeModel>();
            if (entity.PreferredTimes != null)
            {
                preferredTimeModel = entity.PreferredTimes.Select(f => new PreferredTimeModel
                {
                    Action = f.Action,
                    AppointmentId = entity.Id,
                    PreferredTimeId= f.PreferredTimeId,
                    StartTime = f.StartTime,
                    EndTime = f.EndTime,
                    IsEnabled= f.IsEnabled,
                    ModifiedBy= f.ModifiedBy,
                    ModifiedDatetime= f.ModifiedDatetime
                    
                }).ToList();
            }

            return preferredTimeModel;
        }

        public static FlagModel ToFlagModel(this Domain.Entities.FlagEntity entity, string? appointmentId)
        {
            return new FlagModel { FlagId=entity.FlagId,AppointmentId = appointmentId };
        }

        public static List<FlagModel> ToFlagsModel(this Domain.Entities.AppointmentEntity entity)
        {
            List<FlagModel> flagIdsModels = new List<FlagModel>();
            if (entity.Flags != null)
            {
                flagIdsModels = entity.Flags.Select(f => new FlagModel
                {
                    Action = f.Action,
                    AppointmentId = entity.Id,
                    FlagId = f.FlagId,
                    IsFlagValue = f.IsFlagValue
                }).ToList();
            }

            return flagIdsModels;
        }

        public static MedicalNoteModel ToMedicalNoteModel(this Domain.Entities.MedicalNoteEntity entity, string? appointmentId)
        {
            return new MedicalNoteModel { Action = entity.Action, MedicalNoteId = entity.MedicalNoteId, AppointmentId = appointmentId };
        }

        public static List<MedicalNoteModel> ToMedicalNotesModel(this Domain.Entities.AppointmentEntity entity)
        {
            List<MedicalNoteModel> medicalNoteIdModels = new List<MedicalNoteModel>();
            if (entity.MedicalNotes != null)
            {
                medicalNoteIdModels = entity.MedicalNotes.Select(f => new MedicalNoteModel
                {
                    Action = f.Action,
                    AppointmentId = entity.Id,
                    MedicalNoteId = f.MedicalNoteId
                }).ToList();
            }

            return medicalNoteIdModels;
        }

        public static BaseModel ToBaseModel(this BaseEntity entity)
        {
            return new BaseModel
            {
                Id = entity.Id,
                IsEnabled = Convert.ToBoolean(entity.IsEnabled),
                ModifiedBy = entity.ModifiedBy,
                ModifiedDatetime = entity.ModifiedDatetime

            };
        }

        #endregion Entity->Model

        #region Model->Entity

        /// <summary>
        ///  This extension method map  AppointmentModel list to Appointment entity list
        ///  Using for Get All 
        /// </summary>
        /// <param name="appointments"></param>
        /// <returns></returns>
        public static List<Domain.Entities.AppointmentEntity> ToAppointments(this List<AppointmentModel> appointments)
        {
            return appointments.Select(x => new Domain.Entities.AppointmentEntity()
            {
                Id = x.Id,
                EmployeeId = x.EmployeeId,
                RequesterEmployeeId = x.RequesterEmployeeId,
                SchedulerEmployeeId = x.SchedulerEmployeeId,
                DOTId = x.DOTId,
                AuthorizationNumber= x.AuthorizationNumber,
                IsProviderAuthorization = x.IsProviderAuthorization,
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
                IsEnabled = Convert.ToBoolean(x.IsEnabled),
                ModifiedBy = x.ModifiedBy,
                ModifiedDatetime = x.ModifiedDatetime

            }).ToList();
        }

        /// <summary>
        /// This extension method map  AppointmentModel to Appointment entity
        /// Using for Get by Id
        /// </summary>
        /// <param name="appointmentModel"></param>
        /// <returns></returns>
        public static Domain.Entities.AppointmentEntity ToAppointment(this GetAppointmentResponseModel appointmentModel)
        {

            return new Domain.Entities.AppointmentEntity
            {
                Id = appointmentModel.Id,
                EmployeeId = appointmentModel.EmployeeId,
                RequesterEmployeeId = appointmentModel.RequesterEmployeeId,
                SchedulerEmployeeId = appointmentModel.SchedulerEmployeeId,
                DOTId = appointmentModel.DOTId,
                AuthorizationNumber = appointmentModel.AuthorizationNumber,
                IsProviderAuthorization = appointmentModel.IsProviderAuthorization,
                IsEmployerAuthorization= appointmentModel.IsEmployerAuthorization,
                VisitReasonId = appointmentModel.VisitReasonId,
                IsLinkRequired = appointmentModel.IsLinkRequired,
                ProviderId = appointmentModel.ProviderId,
                DateTimeOfVisit = appointmentModel.DateTimeOfVisit,
                ExpectedDuration = appointmentModel.ExpectedDuration,
                PrimaryStatus = appointmentModel.PrimaryStatus,
                SecondaryStatus = appointmentModel.SecondaryStatus,
                TertiaryStatus = appointmentModel.TertiaryStatus,
                IsWalkIn = appointmentModel.IsWalkIn,
                PONumber = appointmentModel.PONumber,
                CostCenter = appointmentModel.CostCenter,
                ContractNumber = appointmentModel.ContractNumber,
                ProjectNumber = appointmentModel.ProjectNumber,
                Authorizer = appointmentModel.Authorizer,
                IsEnabled = Convert.ToBoolean(appointmentModel.IsEnabled),
                ModifiedBy = appointmentModel.ModifiedBy,
                ModifiedDatetime = appointmentModel.ModifiedDatetime
            };
        }

        public static List<Domain.Entities.ProtocolEntity> ToProtocolsEntity(this List<ProtocolModel> models, List<ProtocolItemModel> itemIds)
        {
            List<ProtocolEntity> result = new List<Domain.Entities.ProtocolEntity>();
            if (models != null)
            {
                foreach (var protocol in models)
                {
                    var protocolResult = new ProtocolEntity();
                    protocolResult.ProtocolId = protocol.ProtocolId == null ? "" : protocol.ProtocolId;
                    protocolResult.ProtocolItems = itemIds
                                            .Where(itemId => itemId.ProtocolId == protocolResult.ProtocolId)
                                            .Select(x => new ProtocolItemEntity { ProtocolItemId = x.ProtocolItemId,BillingReasonId=x.BillingReasonId, IsPayToClinic = x.IsPayToClinic, IsChargeToCustomer = x.IsChargeToCustomer}).ToList();
                    result.Add(protocolResult);
                }
            }
            return result;
        }

        public static List<Domain.Entities.ProtocolItemEntity> ToProtocolItemsEntity(this List<ProtocolItemModel> models)
        {
            List<ProtocolItemEntity> result = new List<ProtocolItemEntity>();
            if (models != null)
            {
                result = models.Select(x => new ProtocolItemEntity { ProtocolItemId = x.ProtocolItemId, Action = x.Action }).ToList();
            }
            return result;
        }

        public static List<Domain.Entities.PreferredDayEntity> ToPreferredDaysEntity(this List<PreferredDayModel> models)
        {
            List<PreferredDayEntity> result = new List<PreferredDayEntity>();
            if (models != null)
            {
                result = models.Select(x => new PreferredDayEntity { Day = x.Day}).ToList();
            }
            return result;
        }

        public static List<Domain.Entities.PreferredTimeEntity> ToPreferredTimesEntity(this List<PreferredTimeModel> models, List<PreferredDayModel> days)
        {
            List<PreferredTimeEntity> result = new List<PreferredTimeEntity>();

            if (models != null)
            {
                foreach (var time in models)
                {
                    var preferredTime = new PreferredTimeEntity()
                    {
                        PreferredTimeId = time.PreferredTimeId,
                        StartTime = time.StartTime,
                        EndTime = time.EndTime,
                        PreferredDays = days.Where(x => x.PreferredTimeId == time.PreferredTimeId)
                                            .Select(x => new PreferredDayEntity { Day = x.Day}).ToList(),
                        IsEnabled = time.IsEnabled,
                        ModifiedBy= time.ModifiedBy,
                        ModifiedDatetime= time.ModifiedDatetime,

                    };
                   
                    result.Add(preferredTime);
                }
            }
            return result;
        }

        public static List<Domain.Entities.FlagEntity> ToFlagsEntity(this List<FlagModel> models)
        {
            List<FlagEntity> result = new List<FlagEntity>();
            if (models != null)
            {
                result = models.Select(x => new FlagEntity { FlagId = x.FlagId, IsFlagValue = x.IsFlagValue, Action = x.Action }).ToList();
            }
            return result;
        }

        public static List<Domain.Entities.MedicalNoteEntity> ToMedicalNotesEntity(this List<MedicalNoteModel> models)
        {
            List<MedicalNoteEntity> result = new List<MedicalNoteEntity>();
            if (models != null)
            {
                result = models.Select(x => new MedicalNoteEntity { MedicalNoteId = x.MedicalNoteId, Action = x.Action }).ToList();
            }
            return result;
        }

        public static List<Domain.Entities.LinkEntity> ToLinksEntity(this List<LinkModel> models)
        {
            List<LinkEntity> result = new List<LinkEntity>();
            if (models != null)
            {
                result = models.Select(x => new LinkEntity
                {
                    AppointmentId = x.AppointmentId,
                    LinkedAppointmentId = x.LinkedAppointmentId,
                    LinkedReasonId = x.LinkedReasonId
                }).ToList();
            }
            return result;
        }

        #endregion Model->Entity
    }
}
