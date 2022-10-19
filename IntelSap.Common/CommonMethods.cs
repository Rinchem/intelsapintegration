using nsoftware.IPWorksEDI;

namespace IntelSap.Common;

public class CommonMethods
{
    public static string LogEntireSenderPayload(Rnifsender rnifsender)
    {
        return "Logging entire payload.\n" +
               "Preamble Header: \n" + rnifsender.PreambleHeaderXML + "\n\n" +
               "Delivery Header: \n" + rnifsender.DeliveryHeaderXML + "\n\n" +
               "Service Header: \n" + rnifsender.ServiceHeaderXML + "\n\n" +
               "Service Content: \n" + rnifsender.ServiceContent;
    }

    public static string LogEntireReceiverPayload(Rnifreceiver rnifReceiver)
    {
        return "Logging entire payload.\n" +
               "Preamble Header: \n" + rnifReceiver.PreambleHeaderXML + "\n\n" +
               "Delivery Header: \n" + rnifReceiver.DeliveryHeaderXML + "\n\n" +
               "Service Header: \n" + rnifReceiver.ServiceHeaderXML + "\n\n" +
               "Service Content: \n" + rnifReceiver.ServiceContent;
    }
}