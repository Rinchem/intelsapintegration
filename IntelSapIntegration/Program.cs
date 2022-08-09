using System.Xml.Serialization;
using IntelSapIntegration._3A13;

namespace IntelSapIntegration
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            ConvertXmlToPip();
        }

        public static void ConvertXmlToPip()
        {
            var filePath = @"C:\Users\eschweitzer\Downloads\IntelSAP\3A13 Info\3A13_3~2.XML";

            // Create an instance of the XmlSerializer.
            var serializer = new XmlSerializer(typeof(PurchaseOrderInformationNotification));
            // Read file as stream.
            using var reader = new StreamReader(filePath);
            // Call the Deserialize method to restore the object's state.
            var purchaseOrderNotification = (PurchaseOrderInformationNotification)serializer.Deserialize(reader);

            Console.WriteLine(purchaseOrderNotification?.FromRole.PartnerRoleDescription.ContactInformation.EmailAddress);
        }
    }
}