using System;

namespace ClassLibrary3
{
    public class Account : IDisposable
    {
        string m_id;
        internal Account()
        {
        }

        internal Account(string id)
        {
            m_id = id;
        }

        public void Dispose()
        {
            
        }
    }
}
