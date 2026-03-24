using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public static class Utilidades
    {
       
        public static void cargarImagen(PictureBox picture, string imagen)
        {
            try
            {
                picture.Load(imagen);
            }
            catch (Exception ex)
            {
                picture.Load("https://efectocolibri.com/wp-content/uploads/2021/01/placeholder.png");
               
            }
        }
        public static bool soloNumeros(string cadena)
        {
            foreach (char caracter in cadena)
            {
                if (!(char.IsNumber(caracter)))
                {
                    return false;
                }
            }
            return true;
        }


    }
}
