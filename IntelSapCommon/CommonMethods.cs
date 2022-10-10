using nsoftware.IPWorksEDI;

namespace IntelSapCommon;

public class CommonMethods
{
    public static string LogEntirePayload(Rnifsender rnifsender)
    {
        return "Logging entire payload.\n" +
               "Preamble Header: \n" + rnifsender.PreambleHeaderXML + "\n\n" +
               "Delivery Header: \n" + rnifsender.DeliveryHeaderXML + "\n\n" +
               "Service Header: \n" + rnifsender.ServiceHeaderXML + "\n\n" +
               "Service Content: \n" + rnifsender.ServiceContent;
    }
}