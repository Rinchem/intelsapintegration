using ChemStarWmsDataHelper.Models;
using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class ShipmentReceiptNotificationLineItemBuilder
{
    public static List<ShipmentReceiptNotificationLineItem> Build(
        WmsOrderV1 wmsOrder)
    {
        var transactionsByLot = wmsOrder.InventoryTransactions.GroupBy(transaction =>
        {
            var productInfo = new ProductInfo(transaction.EndUserPartNumber, transaction.SupplierCode,
                transaction.UnitOfMeasure);
            //TODO: Need to pull expiration date from WMS
            return new LotInfo(productInfo, transaction.Lot, new DateOnly(2022, 12, 4));
        });
        var lotsByProduct = transactionsByLot.GroupBy(lot => lot.Key.Product);

        // LINE ITEMS
        var lines = new List<ShipmentReceiptNotificationLineItem>();
        foreach (var lotByProductGroup in lotsByProduct)
        {
            var product = lotByProductGroup.Key;
            var totalProductQuantity = (int)lotByProductGroup
                .SelectMany(lotGroup => lotGroup)
                .Sum(t => t.Quantity);
            var lotGroups = lotByProductGroup.ToList();

            ShipmentReceiptNotificationLineItem newLineItem = new()
            {
                DocumentSubLineReference =
                {
                    GlobalDocumentReferenceTypeCode = "Purchase Order",
                    LineNumber = "CLIENTONLYDB", //TODO Pull From ClientOnly DB.
                    ProprietaryDocumentIdentifier = "CLIENTONLYDB" // TODO Pull From ClientOnly DB.
                },
                GlobalProductUnitOfMeasureCode = product.UnitOfMeasure,
                LotReference = BuildLotReferences(lotGroups),
                ManufacturerProfile = BuildManufacturerProfile(),
                ProductIdentification = BuildProductIdentification(product),
                QuantityInformation = new QuantityInformation
                {
                    AcceptedQuantity =
                    {
                        ProductQuantity = totalProductQuantity
                    },
                    ReceivedQuantity =
                    {
                        ProductQuantity = totalProductQuantity
                    }
                }
            };
            lines.Add(newLineItem);
        }

        return lines;
    }

    private static ProductIdentification BuildProductIdentification(ProductInfo product) =>
        new()
        {
            PartnerProductIdentification =
            {
                GlobalPartnerClassificationCode = "End User",
                ProprietaryProductIdentifier = product.EndUserPartNumber,
                RevisionIdentifier =
                {
                    FreeFormText = "Project"
                }
            }
        };

    private static ManufacturerProfile BuildManufacturerProfile() =>
        new()
        {
            ManufactureDate =
            {
                DateStamp = " "
            },
            CountryOfOrigin =
            {
                GlobalCountryCode = " "
            }
        };

    private static List<LotReference> BuildLotReferences(
        List<IGrouping<LotInfo, WmsOrderInventoryTransactionV1>> lotGroups)
    {
        return lotGroups.Select(lotGroup =>
        {
            var lotInfo = lotGroup.Key;
            var lotTransactions = lotGroup.ToList();
            return new LotReference
            {
                ExpiryDate =
                {
                    DateStamp = lotInfo.ExpirationDate?.ToString("yyyyMMdd")
                },
                ReceivedLot =
                {
                    ProprietaryLotIdentifier = lotInfo.LotNumber
                },
                ReceivedLotQuantity =
                {
                    ProductQuantity = (int)lotTransactions.Sum(t => t.Quantity)
                }
            };
        }).ToList();
    }

    public record ProductInfo(string? EndUserPartNumber, string? Supplier, string? UnitOfMeasure);

    public record LotInfo(ProductInfo Product, string? LotNumber, DateOnly? ExpirationDate);
}