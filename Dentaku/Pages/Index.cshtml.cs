using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Cryptography.X509Certificates;

namespace Dentaku.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public double Num1 { get; set; }    //1つ目

        [BindProperty]
        public double Num2 { get; set; }    //2つ目

        public double Answer { get; set; }  //計算結果
        public bool Err { get; set; } //メッセージ
        public bool ShowResult { get; set; } = false;


        public void OnPostAdd()
        {
            Answer = Num1 + Num2;
            Err = true;
            ShowResult = true;
        }

        public void OnPostSub()
        {
            Answer = Num1 - Num2;
            Err = true;
            ShowResult = true;
        }

        public void OnPostMul()
        {
            Answer = Num1 * Num2;
            Err = true;
            ShowResult = true;
        }

        public void OnPostDiv()
        {
            if (Num2 != 0)
            {
                Answer = Num1 / Num2;
                Err = true;
            }
            else
            {
                Err = false;
            }
            ShowResult = true;
        }

        public void OnPostClear()
        {
            Num1 = 0;
            Num2 = 0;
            Answer = 0;
            Err = true;
            ShowResult = false;
        }
    }
}
