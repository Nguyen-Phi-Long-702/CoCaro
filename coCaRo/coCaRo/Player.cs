using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace coCaRo
{
    public class Player
    {
        private string name; // tên người chơi 

        // Ctrl + R + E -> tự sinh đóng gói
        public string Name { get => name; set => name = value; }

        private Image mark; // kí hiệu dùng của người chơi 
        // tương tự - đóng gói 
        public Image Mark { get => mark; set => mark = value; }

        public Player (string name, Image mark)
        {
            this.Name = name;
            this.Mark = mark;   
        }
    }
}
