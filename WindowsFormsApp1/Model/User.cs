using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1.Model
{
    public class User
    {
        string Login { get; set; }
        string Passvord {  get; set; }

        public User() { }
        public User(string login, string passvord)
        { 
            Login = login;
            Passvord = passvord; 
        }
        
    }
}
