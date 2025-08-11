using CleanArchitecture.Domain.Abstractions;
using CleanArchitecture.Domain.Entities;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Infrastructure.Repositories
{
    public class MemberDapperRepository: IMemberDapperRepository
    {
        private readonly IDbConnection _dbConnection;

        public MemberDapperRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<Member>> GetMembers()
        {
            const string sql = "SELECT * FROM Members";
            return await _dbConnection.QueryAsync<Member>(sql);
        }

        public async Task<Member?> GetMemberById(int id)
        {
            const string sql = "SELECT * FROM Members WHERE Id = @Id";
            return await _dbConnection.QueryFirstOrDefaultAsync<Member>(sql, new { Id = id });
        }
    }
}
