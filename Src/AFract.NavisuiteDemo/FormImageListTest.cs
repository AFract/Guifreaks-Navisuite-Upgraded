using System.Windows.Forms;

namespace AFract.NavisuiteDemo
{
   /// <summary>
   /// Designer test form for the LargeImageIndex / SmallImageIndex drop-down lists of NaviBand.
   /// </summary>
   /// <remarks>
   /// Unlike FormMain, whose ImageLists are filled at runtime, the ImageLists are filled in InitializeComponent from the
   /// form resx (references to the PNG files of ImgLarge and ImgSmall), so that their images also exist at design time.
   /// </remarks>
   public partial class FormImageListTest : Form
   {
      public FormImageListTest()
      {
         InitializeComponent();
      }
   }
}
