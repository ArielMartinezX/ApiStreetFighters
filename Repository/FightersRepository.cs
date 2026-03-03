using Application.Interfaces;
using Dapper;
using Models;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Repository
{
    public class FightersRepository : IFightersRepository
    {
        /*
         TAREA
         1) - EL DELETE VOLVERLO UNA BAJA LOGICA --OK--
         2) - TANTO EL GETALL COMO EL GETBYID VAN A TENER QUE FILTRAR POR ISALIVE 
         3) - VALIDAR LOS METODOS GET CON TRY CATCH
         4) - LOS METODOS QUE DEVUELVAN ROWS VALIDARLOS CON IF PERO LANZAR EXCEPCIONES
         5) - TENER EN CUENTA QUE SI SE USAN TRY CATCH QUE LA EXCEPTION NO VIAJE LIBREMENTE PARA ARRIBA
            (REVISAR COMMANDS Y CONTROLLERS)
         */

        private readonly IDbConnectionFactory _connectionFactory;

        public FightersRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<Fighter>> GetFighters()
        {
            using var db = _connectionFactory.CreateConnection();
            var query = @"SELECT * FROM Fighters
                        WHERE isAlive = 1";
            var result = await db.QueryAsync<Fighter>(query);
            return result.ToList(); 
        }

        public async Task<Fighter> GetFighterById(Guid id)
        {
            using var db = _connectionFactory.CreateConnection();
            return await db.QueryFirstOrDefaultAsync<Fighter>(
                    "SELECT * FROM Fighters WHERE Id = @id AND isAlive = 1",
                    new { Id = id }
                );
        }

        public async Task<bool> DeleteFighter(Guid id)
        {
            using var db = _connectionFactory.CreateConnection();
            var query = @"UPDATE Fighters SET isAlive = 0
                        WHERE id = @Id";
            var rows = await db.ExecuteAsync(query, new { Id = id });
            if(rows > 0)
            {
                return true;
            }
            throw new KeyNotFoundException();
        }

        public async Task<bool> UpdateFighter(Guid id, Fighter fighter)
        {
            fighter.Id = id;
            using var db = _connectionFactory.CreateConnection();
            var query = @"UPDATE Fighters SET name = @Name, description = @Description, 
                        attack = @Attack, defense = @Defense
                        WHERE id = @Id";
            var rows = await db.ExecuteAsync(query, fighter);
            if (rows > 0)
            {
                return true;
            }
            throw new KeyNotFoundException();
        }

        public async Task<Guid> InsertFighter(Fighter fighter)
        {
            fighter.Id = Guid.NewGuid();
            using var db = _connectionFactory.CreateConnection();

            var query = @"INSERT INTO Fighters (id, name, description, attack, defense, isAlive)
                        VALUES (@Id, @Name, @Description, @Attack, @Defense, @IsAlive)";

            await db.ExecuteAsync(query, fighter);
            return fighter.Id;
        }
    }
}
