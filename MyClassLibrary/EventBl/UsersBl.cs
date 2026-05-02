using Microsoft.EntityFrameworkCore;
using MyClassLibrary.IEvent;
using MyClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyClassLibrary.EventBl
{
    public class UsersBl :IRepository
    {
        public readonly Appdb _db;

        public UsersBl(Appdb db)
        {
            _db = db;
        }

        public bool AddUser(UserDetails data)
        {
            if (data == null) { return false; }
            else
            {
                _db.userDetails.Add(data);
                _db.SaveChanges();
                return true;
            } 
        }

        public bool EditUser(UserDetails data)
        {
            if(data == null) { return false; }
            else
            {
                _db.userDetails.Update(data);
                _db.SaveChanges();
                return true;
            }
        }

        public UserDetails GetUser(int id)
        {
            return _db.userDetails.FirstOrDefault(x => x.Id == id);
        }

        public List<UserDetails> GetUsersList()
        {
            return _db.userDetails.AsNoTracking().ToList();
        }
    }
}
