using SaebSMG.Model.Persona;
using SaebSMG.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Repository.Person
{
    internal interface IUserReposirty
    {
        bool AutenticateUser(NetworkCredential credential);
        Result Add(User user);
        Result Edit(User user);
        Result Remove(int id);
        Result GetById(int id, out User user);
        Result GetByUsername(string username, out User user);
        Result GetAll(out List<User> users);
        Result GetAll(bool? active, out List<User> users);
        Result Search(string text, bool isDeleted, out List<User> users);
        Result Activate(int id);
        Result Exist(string username, out bool exists);
        Result UpdatePassword(int userId, string hashedPassword);
    }

}
