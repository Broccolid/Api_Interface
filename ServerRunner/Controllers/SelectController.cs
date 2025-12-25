using Model;
using ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ServerRunner.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SelectController : ControllerBase
    {
        //Select

        [HttpGet]
        [ActionName("PersonSelector")]

        public PersonList SelectAllPersons()
        {
            PersonDB dB = new PersonDB();
            PersonList persons = dB.SelectAll();
            return persons;
        }

        [HttpGet]
        [ActionName("UserSelector")]

        public UserList SelectAllUsers()
        {
            UserDB dB = new UserDB();
            UserList users = dB.SelectAll();
            return users;
        }

        [HttpGet]
        [ActionName("AdminSelector")]

        public AdminList SelectAllAdmins()
        {
            AdminDB dB = new AdminDB();
            AdminList admins = dB.SelectAll();
            return admins;
        }

        [HttpGet]
        [ActionName("GameSelector")]

        public GamesList SelectAllGames()
        {
            GamesDB dB = new GamesDB();
            GamesList games = dB.SelectAll();
            return games;
        }

        [HttpGet]
        [ActionName("LevelSelector")]

        public LevelsList SelectAllLevels()
        {
            LevelsDB dB = new LevelsDB();
            LevelsList levels = dB.SelectAll();
            return levels;
        }

        [HttpGet]
        [ActionName("RoleSelector")]

        public RoleList SelectAllRoles()
        {
            RoleDB dB = new RoleDB();
            RoleList roles = dB.SelectAll();
            return roles;
        }

        [HttpGet]
        [ActionName("UserInGameSelector")]

        public UsersInGameList SelectAllUsersInGame()
        {
            UsersInGameDB dB = new UsersInGameDB();
            UsersInGameList usersInGame = dB.SelectAll();
            return usersInGame;
        }

        //Insert

        [HttpPost]
        [ActionName("InsertAPerson")]
        public int InsertAPerson([FromBody] Person person)
        {
            PersonDB db = new PersonDB();
            db.Insert(person);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertAnUser([FromBody] User user)
        {
            UserDB db = new UserDB();
            db.Insert(user);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertAnAdmin([FromBody] Admin admin)
        {
            AdminDB db = new AdminDB();
            db.Insert(admin);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertAGame([FromBody] Games game)
        {
            GamesDB db = new GamesDB();
            db.Insert(game);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertALevel([FromBody] Levels level)
        {
            LevelsDB db = new LevelsDB();
            db.Insert(level);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertARole([FromBody] Role role)
        {
            RoleDB db = new RoleDB();
            db.Insert(role);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertAnUserInGame([FromBody] UsersInGame userInGame)
        {
            UsersInGameDB db = new UsersInGameDB();
            db.Insert(userInGame);
            int x = db.SaveChanges();
            return x;
        }

        //Update

        [HttpPut]
        public int UpdateAPerson([FromBody] Person person)
        {
            PersonDB db = new PersonDB();
            db.Update(person);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]
        public int UpdateAnUser([FromBody] User user)
        {
            UserDB db = new UserDB();
            db.Update(user);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]
        public int UpdateAnAdmin([FromBody] Admin admin)
        {
            AdminDB db = new AdminDB();
            db.Update(admin);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]
        public int UpdateAGame([FromBody] Games game)
        {
            GamesDB db = new GamesDB();
            db.Update(game);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]
        public int UpdateALevel([FromBody] Levels level)
        {
            LevelsDB db = new LevelsDB();
            db.Update(level);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]
        public int UpdateARole([FromBody] Role role)
        {
            RoleDB db = new RoleDB();
            db.Update(role);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]
        public int UpdateAnUserInGame([FromBody] UsersInGame userInGame)
        {
            UsersInGameDB db = new UsersInGameDB();
            db.Update(userInGame);
            int x = db.SaveChanges();
            return x;
        }

        //Delete

        [HttpDelete("{id}")]
        public int DeleteAPerson(int id)
        {
            Person std = (new PersonDB().SelectAll()).Find(x =>x.Id == id);
            PersonDB db = new PersonDB();
            db.Delete(std);
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("{id}")]
        public int DeleteAUser(int id)
        {
            User user = (new UserDB().SelectAll()).Find(x => x.Id == id);
            UserDB db = new UserDB();
            db.Delete(user);
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("{id}")]
        public int DeleteAnAdmin(int id)
        {
            Admin admin = (new AdminDB().SelectAll()).Find(x => x.Id == id);
            AdminDB db = new AdminDB();
            db.Delete(admin);
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("{id}")]
        public int DeleteAGame(int id)
        {
            Games game = (new GamesDB().SelectAll()).Find(x => x.Id == id);
            GamesDB db = new GamesDB();
            db.Delete(game);
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("{id}")]
        public int DeleteALevel(int id)
        {
            Levels level = (new LevelsDB().SelectAll()).Find(x => x.Id == id);
            LevelsDB db = new LevelsDB();
            db.Delete(level);
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("{id}")]
        public int DeleteARole(int id)
        {
            Role role = (new RoleDB().SelectAll()).Find(x => x.Id == id);
            RoleDB db = new RoleDB();
            db.Delete(role);
            int x = db.SaveChanges();
            return x;
        }

        [HttpDelete("{id}")]
        public int DeleteAnUserInGame(int id)
        {
            UsersInGame userInGame = (new UsersInGameDB().SelectAll()).Find(x => x.Id == id);
            UsersInGameDB db = new UsersInGameDB();
            db.Delete(userInGame);
            int x = db.SaveChanges();
            return x;
        }
    }
}
