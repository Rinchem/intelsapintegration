using System.Globalization;
using ChemStarWmsDataHelper.Models;
using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2;

public class Pip4B2Builder
{
    public static ShipmentReceiptNotification Build(WmsOrderV1 wmsOrder)
    {
        var lines = new List<ShipmentReceiptNotificationLineItem>();
        // LINE ITEMS
        foreach (var lineItem in wmsOrder.Lines)
        {
            ShipmentReceiptNotificationLineItem newLineItem = new()
            {
                DocumentSubLineReference =
                {
                    GlobalDocumentReferenceTypeCode = "Purchase Order",
                    LineNumber = 1, //TODO Pull From ClientOnly DB.
                    ProprietaryDocumentIdentifier = 1 // TODO Pull From ClientOnly DB.
                },
                GlobalProductUnitOfMeasureCode = lineItem.UnitOfMeasure,
                LotReference =
                {
                    ReceivedLot =
                    {
                        // newLineItem.LotReference.ExpiryDate.DateStamp = lineItem.ExpirationDate; //TODO Needs property added.
                        ProprietaryLotIdentifier = lineItem.Lot // TODO Highlighted in red.
                    },
                    ReceivedLotQuantity =
                    {
                        ProductQuantity = Convert.ToInt32(lineItem.CompletedQuantity) // TODO is this Trans.Qty?
                    }
                },
                ManufacturerProfile =
                {
                    CountryOfOrigin =
                    {
                        // newLineItem.ManufacturerProfile.ManufactureDate.DateStamp = lineItem.ManufacturerDate; //TODO Needs property added.
                        // newLineItem.ManufacturerProfile.ReceivedProductSerialNumber.ProprietarySerialIdentifier = "stuff" //TODO PIP missing field.
                        GlobalCountryCode = "TBD" //TODO TBD
                    }
                },
                ProductIdentification =
                {
                    PartnerProductIdentification =
                    {
                        GlobalPartnerClassificationCode = "End User",
                        ProprietaryProductIdentifier = lineItem.EndUserPartNumber, //TODO might be null
                        RevisionIdentifier =
                        {
                            FreeFormText = "ConsignmentOrProject" //TODO Either Or. Not sure yet.
                        }
                    }
                },
                QuantityInformation =
                {
                    AcceptedQuantity =
                    {
                        ProductQuantity = (int)lineItem.CompletedQuantity //TODO Rollup Transaction Qty.
                    },
                    ReceivedQuantity =
                    {
                        ProductQuantity = (int)lineItem.CompletedQuantity //TODO Dunno
                    }
                }
            };
            lines.Add(newLineItem);
        }

        return new ShipmentReceiptNotification
        {
            FromRole =
            {
                PartnerRoleDescription =
                {
                    ContactInformation =
                    {
                        ContactName =
                        {
                            FreeFormText = "TE Contact Name"
                        },
                        TelephoneNumber =
                        {
                            CommunicationsNumber = ""
                        },
                        EmailAddress = "TE Contact Email"
                    },
                    GlobalPartnerRoleClassificationCode = "Consignee",
                    PartnerDescription =
                    {
                        BusinessDescription =
                        {
                            GlobalBusinessIdentifier = 123, // TE DUNS # TODO
                            GlobalSupplyChainCode = "Electronic Components"
                        },
                        GlobalPartnerClassificationCode = "Distributor"
                    }
                }
            },
            GlobalDocumentFunctionCode = "Request",
            ShipmentReceiptInformationResource =
            {
                ContainerTotalCount =
                {
                    CountableAmount = 1
                },
                FreightReference =
                {
                    ProprietaryDocumentIdentifier = wmsOrder.PurchaseOrderNumber
                },
                ReceiptDate =
                {
                    DateTimeStamp = wmsOrder.ActualDeliverDate.ToString() ?? "" //TODO is this 'received date'?
                },
                ReceivedBy =
                {
                    PartnerDescription =
                    {
                        BusinessDescription =
                        {
                            GlobalBusinessIdentifier = 123 // 3PL Corporate DUNS # TODO
                        },
                        GlobalPartnerClassificationCode = "Distributor",
                        PhysicalLocation =
                        {
                            GlobalLocationIdentifier =
                                123 + wmsOrder
                                    .ShipToWarehouseCode, //TODO 3PL Corp Duns# + Alias Tables on ShipToWarehouseCode.
                            PartnerLocationIdentification = new List<PartnerLocationIdentification>
                            {
                                new()
                                {
                                    ProprietaryDomainIdentifier = "Plant",
                                    ProprietaryIdentifierAuthority = "Intel",
                                    ProprietaryLocationIdentifier =
                                        123 + wmsOrder
                                            .ShipToWarehouseCode //TODO ReceivingPlantCode + Alias Table on ShipToWarehouseCode.
                                },
                                new()
                                {
                                    ProprietaryDomainIdentifier = "Storage Location",
                                    ProprietaryIdentifierAuthority = "Intel",
                                    ProprietaryLocationIdentifier = "TBD" //TODO lookup based on lot sent on 3A13
                                }
                            }
                        }
                    }
                },
                ReceivedFrom =
                {
                    PartnerDescription =
                    {
                        BusinessDescription =
                        {
                            BusinessName =
                            {
                                FreeFormText = 123 //Convert.ToInt32(_order.SupplierCode); //TODO ALIAS table
                            }
                        }
                    }
                },
                ShipmentIdentifier =
                {
                    // Shipment Id
                    ProprietaryReferenceIdentifier = "TBD" //TODO TBD
                },
                TransportedBy =
                {
                    PartnerCompanyDescription =
                    {
                        // Transported By Global Id Code.
                        GlobalPartnerClassificationCode = "Carrier",
                        BusinessDescription =
                        {
                            // Add entries to receipt.
                            PartnerBusinessIdentification = new List<PartnerBusinessIdentification>
                            {
                                new()
                                {
                                    ProprietaryBusinessIdentifier = wmsOrder.CarrierService, //TODO ALIAS table
                                    ProprietaryDomainIdentifier = "SCAC"
                                },
                                new()
                                {
                                    ProprietaryBusinessIdentifier = "Service Level",
                                    ProprietaryDomainIdentifier = "Service Level"
                                }
                            }
                        }
                    }
                },
                ShipmentReceiptReportDateTime =
                {
                    // Footer info.
                    // END LINE ITEMS
                    DateTimeStamp = DateTime.Now.ToString(CultureInfo.InvariantCulture) //TODO needs formatting.
                },
                ShipmentReceiptNotificationLineItem = lines
            },
            ThisDocumentGenerationDateTime =
            {
                // This Document Info.
                DateTimeStamp = DateTime.Now.ToString() //TODO needs formatting.
            },
            ToRole =
            {
                PartnerRoleDescription =
                {
                    ContactInformation =
                    {
                        // To Role Contact Info.
                        EmailAddress = "Intel Email Address",
                        TelephoneNumber =
                        {
                            CommunicationsNumber = "123" // Todo Intel Phone #
                        }
                    },
                    GlobalPartnerRoleClassificationCode = "Shipment Information User",
                    PartnerDescription =
                    {
                        BusinessDescription =
                        {
                            GlobalBusinessIdentifier = 123,
                            GlobalSupplyChainCode = "Electronic Components" // TODO Intel DUNS #
                        },
                        GlobalPartnerClassificationCode = "Manufacturer"
                    }
                }
            },
            ThisDocumentIdentifier =
            {
                ProprietaryDocumentIdentifier = wmsOrder.PurchaseOrderNumber
            }
        };
    }
}