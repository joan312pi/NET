using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropEvent
{
    public class Book
    {
        private string m_Title;

        public string Title
        {
            get { 
                return m_Title; 
            }
            set {
                if (!string.IsNullOrEmpty(value))
                {
                    m_Title = value;
                }
            }
        }

        private string m_Author;

        public string Author
        {
            get { return m_Author; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    m_Author = value;
                }
            }
        }

        public string Publisher { get; set; }

        public string ISBN { get; private set; }
        
        public int Price { get => price; set => price = value; }

        private int price;
    }
}
