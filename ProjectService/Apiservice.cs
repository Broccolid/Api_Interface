using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ProjectService
{
    public class Apiservice : IProject
    {
        string uri;
        public HttpClient client;
        public Apiservice()
        {
            uri = "http://localhost:5169";
            client = new HttpClient();
        }

        public async Task<AdminList> GetAllAdmins()
        {
            return await client.GetFromJsonAsync<AdminList>(uri + "/api/Select/AdminSelector");
        }

        public async Task<int> DeleteAnAdmin(int id)
        {
            return (await client.DeleteAsync(uri + "/api/Select/DeleteAnAdmin/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAnAdmin(Admin a)
        {
            return (await client.PutAsJsonAsync<Admin>(uri + "/api/Select/UpdateAnAdmin", a)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAnAdmin(Admin a)
        {
            return (await client.PostAsJsonAsync<Admin>(uri + "/api/Select/InsertAnAdmin", a)).IsSuccessStatusCode ? 1 : 0;
        }


        public async Task<GamesList> GetAllGames()
        {
            return await client.GetFromJsonAsync<GamesList>(uri + "/api/Select/GameSelector");
        }

        public async Task<int> DeleteAGame(int id)
        {
            return (await client.DeleteAsync(uri + "/api/Select/DeleteAGame/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAGame(Games g)
        {
            return (await client.PutAsJsonAsync<Games>(uri + "/api/Select/UpdateAGame", g)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAGame(Games g)
        {
            return (await client.PostAsJsonAsync<Games>(uri + "/api/Select/InsertAGame", g)).IsSuccessStatusCode ? 1 : 0;
        }


        public async Task<LevelsList> GetAllLevels()
        {
            return await client.GetFromJsonAsync<LevelsList>(uri + "/api/Select/LevelSelector");
        }

        public async Task<int> DeleteALevel(int id)
        {
            return (await client.DeleteAsync(uri + "/api/Select/DeleteALevel/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateALevel(Levels l)
        {
            return (await client.PutAsJsonAsync<Levels>(uri + "/api/Select/UpdateALevel", l)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertALevel(Levels l)
        {
            return (await client.PostAsJsonAsync<Levels>(uri + "/api/Select/InsertALevel", l)).IsSuccessStatusCode ? 1 : 0;
        }


        public async Task<PersonList> GetAllPersons()
        {
            return await client.GetFromJsonAsync<PersonList>(uri + "/api/Select/PersonSelector");
        }

        public async Task<int> DeleteAPerson(int id)
        {
            return (await client.DeleteAsync(uri + "/api/Select/DeleteAPerson/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAPerson(Person p)
        {
            return (await client.PutAsJsonAsync<Person>(uri + "/api/Select/UpdateAPerson", p)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAPerson(Person p)
        {
            return (await client.PostAsJsonAsync<Person>(uri + "/api/Select/InsertAPerson", p)).IsSuccessStatusCode ? 1 : 0;
        }


        public async Task<RoleList> GetAllRoles()
        {
            return await client.GetFromJsonAsync<RoleList>(uri + "/api/Select/RoleSelector");
        }

        public async Task<int> DeleteARole(int id)
        {
            return (await client.DeleteAsync(uri + "/api/Select/DeleteARole/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateARole(Role r)
        {
            return (await client.PutAsJsonAsync<Role>(uri + "/api/Select/UpdateARole", r)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertARole(Role r)
        {
            return (await client.PostAsJsonAsync<Role>(uri + "/api/Select/InsertARole", r)).IsSuccessStatusCode ? 1 : 0;
        }


        public async Task<UserList> GetAllUsers()
        {
            return await client.GetFromJsonAsync<UserList>(uri + "/api/Select/UserSelector");
        }

        public async Task<int> DeleteAUser(int id)
        {
            return (await client.DeleteAsync(uri + "/api/Select/DeleteAUser/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAUser(User u)
        {
            return (await client.PutAsJsonAsync<User>(uri + "/api/Select/UpdateAUser", u)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAUser(User u)
        {
            return (await client.PostAsJsonAsync<User>(uri + "/api/Select/InsertAUser", u)).IsSuccessStatusCode ? 1 : 0;
        }


        public async Task<UsersInGameList> GetAllUsersInGame()
        {
            return await client.GetFromJsonAsync<UsersInGameList>(uri + "/api/Select/UserInGameSelector");
        }

        public async Task<int> DeleteAUserInGame(int id)
        {
            return (await client.DeleteAsync(uri + "/api/Select/DeleteAnUserInGame/" + id)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> UpdateAUserInGame(UsersInGame uig)
        {
            return (await client.PutAsJsonAsync<UsersInGame>(uri + "/api/Select/UpdateAnUserInGame", uig)).IsSuccessStatusCode ? 1 : 0;
        }

        public async Task<int> InsertAUserInGame(UsersInGame uig)
        {
            return (await client.PostAsJsonAsync<UsersInGame>(uri + "/api/Select/InsertAnUserInGame", uig)).IsSuccessStatusCode ? 1 : 0;


        }
    }
}
