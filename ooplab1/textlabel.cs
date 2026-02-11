using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ooplab1
{
    internal class textlabeL
    {
        private string _text;
        private int _x;
        private int _y;
        private string _font;
        private string _color;
        private bool _isBold;
        private bool _isItalic;

        public string Text
        { 
            get { return _text; } 
            set { _text = value; }
        }
        public int X
        {
            get { return _x; }
            set { _x = value; }
        }
        public int Y
        {
            get { return _y; }
            set { _y = value; }
        }

        public string Font
        {
            get { return _font; }
            set { _font = value; }
        }

        public string Color
        {
            get { return _color; }
            set { _color= value; }
        }

        public bool isBold
        {
            get { return _isBold; }
            set { _isBold = value; }
        }

        public bool isItalic
        {
            get { return _isItalic; }
            set { _isItalic = value; }
        }

        //

        public textlabeL()
        {
            _text = "меточка";
            _x = 0;
            _y = 0;
            _font = "Arial";
            _color = "black";
            _isBold = false;
            _isItalic = false;
        }
        public textlabeL(string text, int x, int y, string font, string color, bool isBold, bool isItalic)
        {
            _text = "меточка";
            _x = x;
            _y = y;
            _font = font;
            _color = color;
            _isBold = isBold;
            _isItalic = isItalic;
        }
        public void ChangeText(string newText)
        {
            _text = newText;
        }
        public void Move(int dx, int dy)
        {
            _x += dx;
            _y += dy;
        }
        public void ChangeStyle(params string[] styles)
        {
            foreach(string style in styles)
            {
                if (style.Equals("bold", StringComparison.OrdinalIgnoreCase))
                    _isBold = true;
                if (style.Equals("italic", StringComparison.OrdinalIgnoreCase))
                    _isItalic = true;
            }
        }
        public void GetPosition(out int x, out int y)
        {
            x = _x;
            y = _y;
        }
        public override string ToString()
        {
            string style = (_isBold ? "bold" : "") +
                           (_isBold && _isItalic ? "+" : "") +
                           (_isItalic ? "italic" : "");
            if (string.IsNullOrEmpty(style))
                style = "normal";
            return $"textlabel: \"{_text}\" | Позиц.: ({_x}, {_y}) | Щрифт: {_font} | Цвет: {_color} |  Стиль: {style}";
        }






































    }
}
