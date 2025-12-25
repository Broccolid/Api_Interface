using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ProjectService
{
    public interface IProject
    {
        public Task<PersonList> GetAllPersons();
        public Task<int> DeleteAPerson(int id);
        public Task<int> UpdateAPerson(Person p);
        public Task<int> InsertAPerson(Person p);

        public Task<AdminList> GetAllAdmins();
        public Task<int> DeleteAnAdmin(int id);
        public Task<int> UpdateAnAdmin(Admin a);
        public Task<int> InsertAnAdmin(Admin a);

        public Task<GamesList> GetAllGames();
        public Task<int> DeleteAGame(int id);
        public Task<int> UpdateAGame(Games g);
        public Task<int> InsertAGame(Games g);

        public Task<LevelsList> GetAllLevels();
        public Task<int> DeleteALevel(int id);
        public Task<int> UpdateALevel(Levels l);
        public Task<int> InsertALevel(Levels l);  

        public Task<RoleList> GetAllRoles();
        public Task<int> DeleteARole(int id);
        public Task<int> UpdateARole(Role r);
        public Task<int> InsertARole(Role r);

        public Task<UserList> GetAllUsers();
        public Task<int> DeleteAUser(int id);
        public Task<int> UpdateAUser(User u);
        public Task<int> InsertAUser(User u);

        public Task<UsersInGameList> GetAllUsersInGame();
        public Task<int> DeleteAUserInGame(int id);
        public Task<int> UpdateAUserInGame(UsersInGame uig);
        public Task<int> InsertAUserInGame(UsersInGame uig);

    }
}
