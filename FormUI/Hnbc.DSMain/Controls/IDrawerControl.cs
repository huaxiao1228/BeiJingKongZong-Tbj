using Hnbc.DSMain.GroupModel;
namespace Hnbc.DSMain
{
    /// <summary>
    /// 药盒接口
    /// </summary>
    public interface IDrawerControl
    {
        void SetData(MainDrugGroup model, bool isShowName);
        void ClearColor();
        void PaintColor();
    }
}
