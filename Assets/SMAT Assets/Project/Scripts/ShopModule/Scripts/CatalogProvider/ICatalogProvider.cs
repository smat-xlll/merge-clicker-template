namespace SMAT.ShopModule
{
    public interface ICatalogProvider
    {
        IOffer[] Load();
    }
}