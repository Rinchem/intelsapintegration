namespace IntelSap.WasteUpdateTests;

public class WasteUpdatePayload
{
    public record WasteUpdateDatum(
        string Warehouse,
        string ProprietaryLotId,
        string ProductQuantity,
        string ProprietaryProductId
    );

    public List<WasteUpdateDatum> WasteUpdateData { get; }

    public string PayloadLineItems { get; }

    public string Payload =>
        "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\r\n" +
        "<!DOCTYPE Pip4C1InventoryReportNotification SYSTEM \"4C1_MS_V02_03_InventoryReportNotification.dtd\">\r\n" +
        "<Pip4C1InventoryReportNotification>\r\n" +
        "  <fromRole>\r\n" +
        "    <PartnerRoleDescription>\r\n" +
        "      <ContactInformation>\r\n" +
        "        <contactName>\r\n" +
        "          <FreeFormText>Intel</FreeFormText>\r\n" +
        "        </contactName>\r\n" +
        "        <EmailAddress>b2b.tech.support@intel.com</EmailAddress>\r\n" +
        "        <facsimileNumber>\r\n" +
        "          <CommunicationsNumber>000000000</CommunicationsNumber>\r\n" +
        "        </facsimileNumber>\r\n" +
        "        <telephoneNumber>\r\n" +
        "          <CommunicationsNumber>1-877-811-2574</CommunicationsNumber>\r\n" +
        "        </telephoneNumber>\r\n" +
        "      </ContactInformation>\r\n" +
        "      <GlobalPartnerRoleClassificationCode>Inventory Information Provider</GlobalPartnerRoleClassificationCode>\r\n" +
        "      <PartnerDescription>\r\n" +
        "        <BusinessDescription>\r\n" +
        "          <GlobalBusinessIdentifier>047897855</GlobalBusinessIdentifier>\r\n" +
        "          <GlobalSupplyChainCode>Semiconductor Manufacturing</GlobalSupplyChainCode>\r\n" +
        "        </BusinessDescription>\r\n" +
        "        <GlobalPartnerClassificationCode>Manufacturer</GlobalPartnerClassificationCode>\r\n" +
        "      </PartnerDescription>\r\n" +
        "    </PartnerRoleDescription>\r\n" +
        "  </fromRole>\r\n" +
        "  <GlobalDocumentFunctionCode>Request</GlobalDocumentFunctionCode>\r\n" +
        "  <InventoryReport>\r\n" +
        "    <inventoryReportDateTime>\r\n" +
        "      <DateTimeStamp>20220913T000000.000Z</DateTimeStamp>\r\n" +
        "    </inventoryReportDateTime>\r\n" +
        PayloadLineItems +
        "  </InventoryReport>\r\n" +
        "  <thisDocumentGenerationDateTime>\r\n" +
        "    <DateTimeStamp>20221005T101143.000Z</DateTimeStamp>\r\n" +
        "  </thisDocumentGenerationDateTime>\r\n" +
        "  <thisDocumentIdentifier>\r\n" +
        "    <ProprietaryDocumentIdentifier>3PL_DM_InvMovement_101_0000000304187780</ProprietaryDocumentIdentifier>\r\n" +
        "  </thisDocumentIdentifier>\r\n" +
        "  <toRole>\r\n" +
        "    <PartnerRoleDescription>\r\n" +
        "      <ContactInformation>\r\n" +
        "        <contactName>\r\n" +
        "          <FreeFormText>Rinchem</FreeFormText>\r\n" +
        "        </contactName>\r\n" +
        "        <EmailAddress>test@rinchem.com</EmailAddress>\r\n" +
        "        <telephoneNumber>\r\n" +
        "          <CommunicationsNumber>3PL telephone Number</CommunicationsNumber>\r\n" +
        "        </telephoneNumber>\r\n" +
        "      </ContactInformation>\r\n" +
        "      <GlobalPartnerRoleClassificationCode>Inventory Information User</GlobalPartnerRoleClassificationCode>\r\n" +
        "      <PartnerDescription>\r\n" +
        "        <BusinessDescription>\r\n" +
        "          <GlobalBusinessIdentifier>002208627</GlobalBusinessIdentifier>\r\n" +
        "          <GlobalSupplyChainCode>Semiconductor Manufacturing</GlobalSupplyChainCode>\r\n" +
        "        </BusinessDescription>\r\n" +
        "        <GlobalPartnerClassificationCode>Warehouser</GlobalPartnerClassificationCode>\r\n" +
        "      </PartnerDescription>\r\n" +
        "    </PartnerRoleDescription>\r\n" +
        "  </toRole>\r\n" +
        "</Pip4C1InventoryReportNotification>\r\n";

    public WasteUpdatePayload(List<WasteUpdateDatum> wasteUpdateData)
    {
        WasteUpdateData = wasteUpdateData;
        PayloadLineItems = CreateLineItems();
    }

    private string CreateLineItems() =>
        WasteUpdateData.Select(w =>
                "    <InventoryReportLineItem>\r\n" +
                "      <DocumentReference>\r\n" +
                "        <DateTimeStamp>20221005T101143.000Z</DateTimeStamp>\r\n" +
                "        <GlobalDocumentReferenceTypeCode>Purchase Order</GlobalDocumentReferenceTypeCode>\r\n" +
                "        <LineItemNumber>00010</LineItemNumber>\r\n" +
                "        <ProprietaryDocumentIdentifier>4502330863</ProprietaryDocumentIdentifier>\r\n" +
                "      </DocumentReference>\r\n" +
                "      <GlobalProductUnitOfMeasureCode>Gram</GlobalProductUnitOfMeasureCode>\r\n" +
                "      <IntraCompanyTransfer>\r\n" +
                "        <inTransitFrom>\r\n" +
                "          <PartnerDescription>\r\n" +
                "            <BusinessDescription>\r\n" +
                "              <PartnerBusinessIdentification>\r\n" +
                "                <ProprietaryBusinessIdentifier>RM01</ProprietaryBusinessIdentifier>\r\n" +
                "                <ProprietaryDomainIdentifier>From Storage Location</ProprietaryDomainIdentifier>\r\n" +
                "                <ProprietaryIdentifierAuthority>Intel</ProprietaryIdentifierAuthority>\r\n" +
                "              </PartnerBusinessIdentification>\r\n" +
                "            </BusinessDescription>\r\n" +
                "            <GlobalPartnerClassificationCode>Manufacturer</GlobalPartnerClassificationCode>\r\n" +
                "            <PhysicalLocation/>\r\n" +
                "          </PartnerDescription>\r\n" +
                "        </inTransitFrom>\r\n" +
                "        <inTransitQuantity>\r\n" +
                $"          <ProductQuantity>{w.ProductQuantity}</ProductQuantity>\r\n" +
                "        </inTransitQuantity>\r\n" +
                "        <inTransitTo>\r\n" +
                "          <PartnerDescription>\r\n" +
                "            <BusinessDescription>\r\n" +
                "              <PartnerBusinessIdentification>\r\n" +
                "                <ProprietaryBusinessIdentifier>RM01</ProprietaryBusinessIdentifier>\r\n" +
                "                <ProprietaryDomainIdentifier>To Storage Location</ProprietaryDomainIdentifier>\r\n" +
                "                <ProprietaryIdentifierAuthority>Intel</ProprietaryIdentifierAuthority>\r\n" +
                "              </PartnerBusinessIdentification>\r\n" +
                "            </BusinessDescription>\r\n" +
                "            <GlobalPartnerClassificationCode>Manufacturer</GlobalPartnerClassificationCode>\r\n" +
                "            <PhysicalLocation/>\r\n" +
                "          </PartnerDescription>\r\n" +
                "        </inTransitTo>\r\n" +
                "      </IntraCompanyTransfer>\r\n" +
                "      <inventoryLocation>\r\n" +
                "        <PartnerDescription>\r\n" +
                "          <BusinessDescription/>\r\n" +
                "          <GlobalPartnerClassificationCode>Warehouser</GlobalPartnerClassificationCode>\r\n" +
                "          <PhysicalLocation/>\r\n" +
                "        </PartnerDescription>\r\n" +
                "      </inventoryLocation>\r\n" +
                "      <inventoryOwner>\r\n" +
                "        <BusinessDescription>\r\n" +
                "          <PartnerBusinessIdentification>\r\n" +
                $"            <ProprietaryBusinessIdentifier>{w.Warehouse}</ProprietaryBusinessIdentifier>\r\n" +
                "            <ProprietaryDomainIdentifier>Plant</ProprietaryDomainIdentifier>\r\n" +
                "            <ProprietaryIdentifierAuthority>Intel</ProprietaryIdentifierAuthority>\r\n" +
                "          </PartnerBusinessIdentification>\r\n" +
                "        </BusinessDescription>\r\n" +
                "      </inventoryOwner>\r\n" +
                "      <InventoryProductQuantity>\r\n" +
                "        <GlobalInventoryCode>Available</GlobalInventoryCode>\r\n" +
                "        <InventoryItemIdentification>\r\n" +
                $"          <ProprietaryLotIdentifier>{w.ProprietaryLotId}</ProprietaryLotIdentifier>\r\n" +
                "          <SerialNumberIdentification>\r\n" +
                "            <ProprietarySerialIdentifier>101_Available</ProprietarySerialIdentifier>\r\n" +
                "          </SerialNumberIdentification>\r\n" +
                "        </InventoryItemIdentification>\r\n" +
                $"        <ProductQuantity>{w.ProductQuantity}</ProductQuantity>\r\n" +
                "      </InventoryProductQuantity>\r\n" +
                "      <ProductIdentification>\r\n" +
                "        <PartnerProductIdentification>\r\n" +
                "          <GlobalPartnerClassificationCode>End User</GlobalPartnerClassificationCode>\r\n" +
                $"          <ProprietaryProductIdentifier>{w.ProprietaryProductId}</ProprietaryProductIdentifier>\r\n" +
                "        </PartnerProductIdentification>\r\n" +
                "      </ProductIdentification>\r\n" +
                "    </InventoryReportLineItem>\r\n")
            .Aggregate("", (x, y) => x + y);
}