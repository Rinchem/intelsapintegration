using System.Xml.Serialization;

namespace IntelSapIntegration._4C1;

[XmlRoot(ElementName = "Pip4C1InventoryReportNotification")]
public class InventoryReportNotification
{

    [XmlElement(ElementName = "fromRole")]
    public FromRole FromRole { get; set; }

    [XmlElement(ElementName = "GlobalDocumentFunctionCode")]
    public string GlobalDocumentFunctionCode { get; set; }

    [XmlElement(ElementName = "InventoryReport")]
    public InventoryReport InventoryReport { get; set; }

    [XmlElement(ElementName = "thisDocumentGenerationDateTime")]
    public ThisDocumentGenerationDateTime ThisDocumentGenerationDateTime { get; set; }

    [XmlElement(ElementName = "thisDocumentIdentifier")]
    public ThisDocumentIdentifier ThisDocumentIdentifier { get; set; }

    [XmlElement(ElementName = "toRole")]
    public ToRole ToRole { get; set; }
}

[XmlRoot(ElementName = "contactName")]
public class ContactName
{

	[XmlElement(ElementName = "FreeFormText")]
	public string FreeFormText { get; set; }
}

[XmlRoot(ElementName = "facsimileNumber")]
public class FacsimileNumber
{

	[XmlElement(ElementName = "CommunicationsNumber")]
	public object CommunicationsNumber { get; set; }
}

[XmlRoot(ElementName = "telephoneNumber")]
public class TelephoneNumber
{

	[XmlElement(ElementName = "CommunicationsNumber")]
	public string CommunicationsNumber { get; set; }
}

[XmlRoot(ElementName = "ContactInformation")]
public class ContactInformation
{

	[XmlElement(ElementName = "contactName")]
	public ContactName ContactName { get; set; }

	[XmlElement(ElementName = "EmailAddress")]
	public string EmailAddress { get; set; }

	[XmlElement(ElementName = "facsimileNumber")]
	public FacsimileNumber FacsimileNumber { get; set; }

	[XmlElement(ElementName = "telephoneNumber")]
	public TelephoneNumber TelephoneNumber { get; set; }
}

[XmlRoot(ElementName = "BusinessDescription")]
public class BusinessDescription
{

	[XmlElement(ElementName = "GlobalBusinessIdentifier")]
	public int GlobalBusinessIdentifier { get; set; }

	[XmlElement(ElementName = "GlobalSupplyChainCode")]
	public string GlobalSupplyChainCode { get; set; }

	[XmlElement(ElementName = "PartnerBusinessIdentification")]
	public PartnerBusinessIdentification PartnerBusinessIdentification { get; set; }
}

[XmlRoot(ElementName = "PartnerDescription")]
public class PartnerDescription
{

	[XmlElement(ElementName = "BusinessDescription")]
	public BusinessDescription BusinessDescription { get; set; }

	[XmlElement(ElementName = "GlobalPartnerClassificationCode")]
	public string GlobalPartnerClassificationCode { get; set; }

	[XmlElement(ElementName = "PhysicalLocation")]
	public object PhysicalLocation { get; set; }
}

[XmlRoot(ElementName = "PartnerRoleDescription")]
public class PartnerRoleDescription
{

	[XmlElement(ElementName = "ContactInformation")]
	public ContactInformation ContactInformation { get; set; }

	[XmlElement(ElementName = "GlobalPartnerRoleClassificationCode")]
	public string GlobalPartnerRoleClassificationCode { get; set; }

	[XmlElement(ElementName = "PartnerDescription")]
	public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "fromRole")]
public class FromRole
{

	[XmlElement(ElementName = "PartnerRoleDescription")]
	public PartnerRoleDescription PartnerRoleDescription { get; set; }
}

[XmlRoot(ElementName = "inventoryReportDateTime")]
public class InventoryReportDateTime
{

	[XmlElement(ElementName = "DateTimeStamp")]
	public string DateTimeStamp { get; set; }
}

[XmlRoot(ElementName = "DocumentReference")]
public class DocumentReference
{

	[XmlElement(ElementName = "DateTimeStamp")]
	public string DateTimeStamp { get; set; }

	[XmlElement(ElementName = "GlobalDocumentReferenceTypeCode")]
	public string GlobalDocumentReferenceTypeCode { get; set; }

	[XmlElement(ElementName = "LineItemNumber")]
	public int LineItemNumber { get; set; }

	[XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
	public string ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "PartnerBusinessIdentification")]
public class PartnerBusinessIdentification
{

	[XmlElement(ElementName = "ProprietaryBusinessIdentifier")]
	public string ProprietaryBusinessIdentifier { get; set; }

	[XmlElement(ElementName = "ProprietaryDomainIdentifier")]
	public string ProprietaryDomainIdentifier { get; set; }

	[XmlElement(ElementName = "ProprietaryIdentifierAuthority")]
	public string ProprietaryIdentifierAuthority { get; set; }
}

[XmlRoot(ElementName = "inTransitFrom")]
public class InTransitFrom
{

	[XmlElement(ElementName = "PartnerDescription")]
	public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "inTransitQuantity")]
public class InTransitQuantity
{

	[XmlElement(ElementName = "ProductQuantity")]
	public double ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "inTransitTo")]
public class InTransitTo
{

	[XmlElement(ElementName = "PartnerDescription")]
	public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "IntraCompanyTransfer")]
public class IntraCompanyTransfer
{

	[XmlElement(ElementName = "inTransitFrom")]
	public InTransitFrom InTransitFrom { get; set; }

	[XmlElement(ElementName = "inTransitQuantity")]
	public InTransitQuantity InTransitQuantity { get; set; }

	[XmlElement(ElementName = "inTransitTo")]
	public InTransitTo InTransitTo { get; set; }
}

[XmlRoot(ElementName = "inventoryLocation")]
public class InventoryLocation
{

	[XmlElement(ElementName = "PartnerDescription")]
	public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "inventoryOwner")]
public class InventoryOwner
{

	[XmlElement(ElementName = "BusinessDescription")]
	public BusinessDescription BusinessDescription { get; set; }
}

[XmlRoot(ElementName = "SerialNumberIdentification")]
public class SerialNumberIdentification
{

	[XmlElement(ElementName = "ProprietarySerialIdentifier")]
	public string ProprietarySerialIdentifier { get; set; }
}

[XmlRoot(ElementName = "InventoryItemIdentification")]
public class InventoryItemIdentification
{

	[XmlElement(ElementName = "ProprietaryLotIdentifier")]
	public string ProprietaryLotIdentifier { get; set; }

	[XmlElement(ElementName = "SerialNumberIdentification")]
	public SerialNumberIdentification SerialNumberIdentification { get; set; }
}

[XmlRoot(ElementName = "InventoryProductQuantity")]
public class InventoryProductQuantity
{

	[XmlElement(ElementName = "GlobalInventoryCode")]
	public string GlobalInventoryCode { get; set; }

	[XmlElement(ElementName = "InventoryItemIdentification")]
	public InventoryItemIdentification InventoryItemIdentification { get; set; }

	[XmlElement(ElementName = "ProductQuantity")]
	public double ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "PartnerProductIdentification")]
public class PartnerProductIdentification
{

	[XmlElement(ElementName = "GlobalPartnerClassificationCode")]
	public string GlobalPartnerClassificationCode { get; set; }

	[XmlElement(ElementName = "ProprietaryProductIdentifier")]
	public string ProprietaryProductIdentifier { get; set; }
}

[XmlRoot(ElementName = "ProductIdentification")]
public class ProductIdentification
{

	[XmlElement(ElementName = "PartnerProductIdentification")]
	public PartnerProductIdentification PartnerProductIdentification { get; set; }
}

[XmlRoot(ElementName = "InventoryReportLineItem")]
public class InventoryReportLineItem
{

	[XmlElement(ElementName = "DocumentReference")]
	public DocumentReference DocumentReference { get; set; }

	[XmlElement(ElementName = "GlobalProductUnitOfMeasureCode")]
	public string GlobalProductUnitOfMeasureCode { get; set; }

	[XmlElement(ElementName = "IntraCompanyTransfer")]
	public IntraCompanyTransfer IntraCompanyTransfer { get; set; }

	[XmlElement(ElementName = "inventoryLocation")]
	public InventoryLocation InventoryLocation { get; set; }

	[XmlElement(ElementName = "inventoryOwner")]
	public InventoryOwner InventoryOwner { get; set; }

	[XmlElement(ElementName = "InventoryProductQuantity")]
	public InventoryProductQuantity InventoryProductQuantity { get; set; }

	[XmlElement(ElementName = "ProductIdentification")]
	public ProductIdentification ProductIdentification { get; set; }
}

[XmlRoot(ElementName = "InventoryReport")]
public class InventoryReport
{

	[XmlElement(ElementName = "inventoryReportDateTime")]
	public InventoryReportDateTime InventoryReportDateTime { get; set; }

	[XmlElement(ElementName = "InventoryReportLineItem")]
	public List<InventoryReportLineItem> InventoryReportLineItem { get; set; }
}

[XmlRoot(ElementName = "thisDocumentGenerationDateTime")]
public class ThisDocumentGenerationDateTime
{

	[XmlElement(ElementName = "DateTimeStamp")]
	public string DateTimeStamp { get; set; }
}

[XmlRoot(ElementName = "thisDocumentIdentifier")]
public class ThisDocumentIdentifier
{

	[XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
	public string ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "toRole")]
public class ToRole
{

	[XmlElement(ElementName = "PartnerRoleDescription")]
	public PartnerRoleDescription PartnerRoleDescription { get; set; }
}

