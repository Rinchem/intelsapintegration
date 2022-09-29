using ChemStarCommon.Exceptions;
using ChemStarCommon.ExtensionMethods;
using ChemStarEmailHelper;
using ChemStarEmailHelper.Emails;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace IntelSap.AdvanceShipmentNotification.Tests.MockImplementations;

public class MockEmailController : EmailController
{
    private readonly EmailOptions _emailOptions;

    public MockEmailController(IConfigurationSection emailOptions) : base(emailOptions)
    {
        _emailOptions = new EmailOptions(emailOptions);
    }

    public MockEmailController(EmailOptions emailOptions) : base(emailOptions)
    {
        _emailOptions = emailOptions;
    }

    // /// <summary>
    // /// Exposed method to be used to send emails directed to internal(apart of Chem-Star/Rinchem) Technical Support members.
    // /// </summary>
    // public new void SendTechnicalSupportEmail(string message, string subject = "Technical Support Issue", Email.ContentType contentType = Email.ContentType.Plain)
    // {
    //     try
    //     {
    //         var fromEmail = _emailOptions.TechnicalSupportFromEmail;
    //         if (string.IsNullOrEmpty(fromEmail)) fromEmail = _emailOptions.DefaultFromEmail;
    //
    //         var email = new Email
    //         (
    //             _emailOptions.TechnicalSupportToEmails.Any()
    //                 ? _emailOptions.TechnicalSupportToEmails
    //                 : _emailOptions.DefaultToEmails,
    //             _emailOptions.TechnicalSupportCcEmails.Any()
    //                 ? _emailOptions.TechnicalSupportCcEmails
    //                 : _emailOptions.DefaultCcEmails,
    //             _emailOptions.TechnicalSupportBccEmails.Any()
    //                 ? _emailOptions.TechnicalSupportBccEmails
    //                 : _emailOptions.DefaultBccEmails,
    //             fromEmail,
    //             subject,
    //             message,
    //             contentType
    //         );
    //
    //         Log.Debug(email.Serialize() + "Host:" + _emailOptions.Host + "Port: " + _emailOptions.Port + 
    //                   "HostUsername: " + _emailOptions.HostUsername + "HostPassword: " + _emailOptions.HostPassword + 
    //                   "ProjectId: " + _emailOptions.ProjectIdentifier);
    //     }
    //     catch (Exception e)
    //     {
    //         var msg = "Technical Support email failed to send.";
    //         Log.Debug(e, msg);
    //         throw new ChemStarTechnicalException(msg, e);
    //     }
    // }

    // /// <summary>
    // /// Exposed method to be used to send emails directed to internal(apart of Chem-Star/Rinchem) Technical Support members.
    // /// Different from the based SendTechnicalSupportEmail(), this method does not rethrow any caught exceptions and returns a Boolean.
    // /// </summary>
    // public new bool TrySendTechnicalSupportEmail(string message, string subject = "Technical Support Issue", Email.ContentType contentType = Email.ContentType.Plain)
    // {
    //     try
    //     {
    //         SendTechnicalSupportEmail(message, subject, contentType);
    //         return true;
    //     }
    //     catch (Exception e)
    //     {
    //         Log.Error(e, "Technical Support email failed to send.");
    //         return false;
    //     }
    // }
}