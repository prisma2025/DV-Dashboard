export default interface MerchOrderOverviewItem{
    articleName: string;
    variationName: string | null;
    belongsToPackage: boolean;
    orderCount: number;
}