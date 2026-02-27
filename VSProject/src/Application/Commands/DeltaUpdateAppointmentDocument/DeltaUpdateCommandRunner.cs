using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Domain.Entities.AppointmentDocuments;
using WorkCare.Appointment.Domain.ValueObjects;

namespace WorkCare.Appointment.Application.Commands.DeltaUpdateAppointmentDocument
{
    public class DeltaUpdateCommandRunner : ICommandRunner<DeltaUpdateCommand, Task<Result<Maybe<AppointmentId>>>>
    {
        private readonly ILogger<DeltaUpdateCommandRunner> _logger;
        private readonly IAppointmentDocumentRepository _appointmentDocRepository;
        private readonly IIdentificationService _identificationService;
        private readonly ITimeService _timeService;
        private readonly DeltaUpdateCommand _command;
        private readonly IConfigVariable _configVars;
        private readonly IMicroService _microService;

        public DeltaUpdateCommandRunner(ILogger<DeltaUpdateCommandRunner> logger, IAppointmentDocumentRepository appointmentDocRepository, IIdentificationService identificationService, ITimeService timeService, DeltaUpdateCommand command, IConfigVariable configVars, IMicroService microService)
        {
            _logger = logger;
            _appointmentDocRepository = appointmentDocRepository;
            _identificationService = identificationService;
            _timeService = timeService;
            _command = command;
            _configVars = configVars;
            _microService = microService;
        }
        public async Task<Result<Maybe<AppointmentId>>> Execute()
        {
            if (_configVars.GetData("AllowIdValidation") == "true")
            {

                ///Appointment exist or not
                if (!string.IsNullOrEmpty(_command.AppointmentId))
                {
                    var validAppointmentId = await _microService.IsAppointmentExist(_command.AppointmentId, _command.Token);

                    if (validAppointmentId.IsFailure)
                    {
                        throw new Exception(validAppointmentId.Error);
                    }

                    if (!validAppointmentId.Value)
                    {
                        return Result.Success(Maybe<AppointmentId>.None);
                    }
                }
            }
            var existingData = await _appointmentDocRepository.GetbyIdAsync(_command.AppointmentId);
            if (existingData.HasNoValue)
            {
                return Result.Success(Maybe<AppointmentId>.None);
            }
            #region New changes
            foreach (var doc in _command.Documents)
            {
                if (string.IsNullOrWhiteSpace(doc.Id))
                {
                    var idResult = await _identificationService.GetId("Appointment_Document", _command.Token);
                    if (idResult.IsFailure)
                    {
                        Result.Failure(idResult.Error);
                    }
                    var document = new DocumentEntity(idResult.Value, _command.AppointmentId, doc.DocumentId, doc.TypeId,doc.DocumentStatusId,
                        doc.TypeSource, doc.ElectronicFormat != null ? doc.ElectronicFormat : null,
                        doc.IsRequired != null ? (bool)doc.IsRequired : false, doc.IsSecondary != null ? (bool)doc.IsSecondary : false, !string.IsNullOrWhiteSpace(doc.DocumentId) ? true : false,
                        !string.IsNullOrWhiteSpace(doc.DocumentId) ? _command.ModifiedDatetime : null,
                        _command.IsEnabled, _command.ModifiedBy, _command.ModifiedDatetime,
                        new RejectionStatusEntity(false, null, null,
                       _command.ModifiedBy, _command.ModifiedDatetime),doc.IsViewableByExternalER);
                    await _appointmentDocRepository.CreateAsync(document);
                }
                else
                {
                    if (!doc.IsEnabled)
                    {
                        await _appointmentDocRepository.DisableAppointmentDocuments(doc.Id, _command.ModifiedBy, (DateTime)_command.ModifiedDatetime);
                    }
                    else
                    {

                        var existingDoc = existingData.Value.Documents.Where(x => x.Id == doc.Id).FirstOrDefault();
                        if(existingDoc == null)
                        {
                            _logger.LogInformation($"Existing Document Not Found for Id: {doc.Id} and AppointmentId: {_command.AppointmentId}");
                        }
                        if (existingDoc != null)
                        {
                            DocumentEntity patchReq = BuildRequestEntity(existingDoc, doc);
                            // if there is no changes b/w incoming and existing the do nothing
                            if (existingDoc != null && IsDocModified(existingDoc, patchReq))
                            {
                                if (existingDoc.DocumentId == patchReq.DocumentId)
                                {
                                    if (existingDoc.RejectionStatus.IsRejected == patchReq.RejectionStatus.IsRejected)
                                    {
                                        if (existingDoc.RejectionStatus.RejectedReason != null && patchReq.RejectionStatus.RejectedReason != null)
                                        {
                                            if (existingDoc.RejectionStatus.RejectedReason.Value != patchReq.RejectionStatus.RejectedReason.Value ||
                                                existingDoc.RejectionStatus.OtherReason != patchReq.RejectionStatus.OtherReason)
                                            {
                                                if (patchReq.RejectionStatus.RejectedReason.Value != "OTHER")
                                                {
                                                    patchReq.RejectionStatus.EmptyOtherReason();
                                                }
                                                patchReq.RejectionStatus.SetChangeTracking(_command.ModifiedBy, _command.ModifiedDatetime);
                                            }
                                        }
                                        else if ((existingDoc.RejectionStatus.RejectedReason == null && patchReq.RejectionStatus.IsRejected != null) ||
                                            (existingDoc.RejectionStatus.RejectedReason != null && patchReq.RejectionStatus.IsRejected == null))
                                        {
                                            patchReq.RejectionStatus.SetChangeTracking(_command.ModifiedBy, _command.ModifiedDatetime);
                                        }
                                    }
                                    else
                                    {
                                        // if existing rejection status is false and incoming is true then receipt status will be true
                                        if (!existingDoc.RejectionStatus.IsRejected && patchReq.RejectionStatus.IsRejected)
                                        {
                                            patchReq.SetReceiptStatus();
                                            patchReq.RejectionStatus.SetChangeTracking(_command.ModifiedBy, _command.ModifiedDatetime);
                                        }
                                        else
                                        {
                                            patchReq.RejectionStatus.DisableRejectionStatus();
                                            patchReq.RejectionStatus.SetChangeTracking(_command.ModifiedBy, _command.ModifiedDatetime);
                                            patchReq.SetReceiptStatus();
                                        }
                                    }
                                }
                                else
                                {
                                    if (string.IsNullOrWhiteSpace(existingDoc.DocumentId) && !string.IsNullOrWhiteSpace(patchReq.DocumentId))
                                    {
                                        patchReq.SetEntryDatetime(_command.ModifiedDatetime);
                                    }
                                    patchReq.RejectionStatus.DisableRejectionStatus();
                                    patchReq.RejectionStatus.SetChangeTracking(_command.ModifiedBy, _command.ModifiedDatetime);
                                    patchReq.SetReceiptStatus();
                                }
                                var idResult = await _appointmentDocRepository.PatchUpdateAsync(patchReq);
                                if (idResult.IsFailure)
                                {
                                    return Result.Failure<Maybe<AppointmentId>>(idResult.Error);
                                }
                            }
                        }
                    }
                }
            }
            #endregion

            return Result.Success(Maybe.From(new AppointmentId(_command.AppointmentId)));
        }
        private bool IsDocModified(DocumentEntity existingDoc, DocumentEntity incomingDoc)
        {
            if (existingDoc.DocumentId == incomingDoc.DocumentId &&
                existingDoc.TypeId == incomingDoc.TypeId &&
                existingDoc.TypeSource == incomingDoc.TypeSource &&
                existingDoc.IsRequired == incomingDoc.IsRequired &&
                existingDoc.ReceiptStatus == incomingDoc.ReceiptStatus &&
                existingDoc.ElectronicFormat == incomingDoc.ElectronicFormat &&
                existingDoc.RejectionStatus.IsRejected == incomingDoc.RejectionStatus.IsRejected
                )
            {
                if (existingDoc.RejectionStatus.RejectedReason != null && incomingDoc.RejectionStatus.RejectedReason != null)
                {
                    if (existingDoc.DocumentId == incomingDoc.DocumentId &&
                    existingDoc.TypeId == incomingDoc.TypeId &&
                    existingDoc.TypeSource == incomingDoc.TypeSource &&
                    existingDoc.IsRequired == incomingDoc.IsRequired &&
                    existingDoc.ReceiptStatus == incomingDoc.ReceiptStatus &&
                    existingDoc.ElectronicFormat == incomingDoc.ElectronicFormat &&
                    existingDoc.RejectionStatus.IsRejected == incomingDoc.RejectionStatus.IsRejected &&
                    existingDoc.RejectionStatus.RejectedReason.Value == incomingDoc.RejectionStatus.RejectedReason.Value &&
                    existingDoc.RejectionStatus.OtherReason == incomingDoc.RejectionStatus.OtherReason)
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
        private DocumentEntity BuildRequestEntity(DocumentEntity existingDoc, Document request)
        {
            return new DocumentEntity(
                    request.Id,
                    _command.AppointmentId,
                    string.IsNullOrWhiteSpace(request.DocumentId) ? existingDoc.DocumentId : request.DocumentId,
                    string.IsNullOrWhiteSpace(request.TypeId) ? existingDoc.TypeId : request.TypeId,
                    request.DocumentStatusId != null ?request.DocumentStatusId: existingDoc.DocumentStatusId,
                    string.IsNullOrWhiteSpace(request.TypeSource) ? existingDoc.TypeSource : request.TypeSource,
                    request.ElectronicFormat != null ? request.ElectronicFormat : existingDoc.ElectronicFormat,
                    request.IsRequired != null ? (bool)request.IsRequired : existingDoc.IsRequired,
                    request.IsSecondary != null ? (bool)request.IsSecondary : existingDoc.IsSecondary,
                    existingDoc.ReceiptStatus,
                    existingDoc.EntryDatetime,
                    request.IsEnabled,
                    _command.ModifiedBy,
                    _command.ModifiedDatetime,
                    new RejectionStatusEntity(
                        request.RejectionStatus != null && request.RejectionStatus.IsRejected != null ? (bool)request.RejectionStatus.IsRejected : existingDoc.RejectionStatus.IsRejected,
                        request.RejectionStatus != null && request.RejectionStatus.RejectedReason != null ? request.RejectionStatus.RejectedReason : existingDoc.RejectionStatus.RejectedReason,
                        request.RejectionStatus != null && request.RejectionStatus.OtherReason != null ? request.RejectionStatus.OtherReason : existingDoc.RejectionStatus.OtherReason,
                        existingDoc.RejectionStatus.ModifiedBy,
                        existingDoc.RejectionStatus.ModifiedDatetime
                        ),request.IsViewableByExternalER != null ? request.IsViewableByExternalER:existingDoc.IsViewableByExternalER);
        }
    }
}
