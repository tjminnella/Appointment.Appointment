using Dapper;
using System.Data;
using System.Data.Common;
using static Dapper.SqlMapper;

namespace WorkCare.Appointment.Infrastructure.Data
{
    public abstract class AbstractDB : IDisposable
    {
        private int _commandTimeout;
        private DbTransaction? _transaction;

        public DbConnection? Connection { get; private set; }
        public IDbTransaction? Transaction => _transaction;

        public void Dispose()
        {
            if (Connection != null && Connection.State != ConnectionState.Closed)
            {
                if (_transaction != null)
                {
                    _transaction.Rollback();
                    _transaction.Dispose();
                }
                Connection.Close();
            }
            Connection?.Close();
            Connection?.Dispose();
        }

        protected void InitDatabase(DbConnection? connection, int commandTimeout)
        {
            Connection = connection;
            _commandTimeout = commandTimeout;
        }

        public void BeginTransaction(IsolationLevel isolation = IsolationLevel.ReadCommitted)
        {
            _transaction = Connection?.BeginTransaction();
        }

        public void CommitTransaction()
        {
            _transaction?.Commit();
            _transaction = null;
        }

        public void RollbackTransaction()
        {
            _transaction?.Rollback();
            _transaction = null;
        }

        public int Execute(string sql, dynamic? param = null)
        {
            return Connection.Execute(sql, param as object, _transaction, _commandTimeout);
        }

        public async Task<int> ExecuteAsync(string sql, dynamic? param = null, CommandType commandType = CommandType.Text)
        {
            return await Connection.ExecuteAsync(sql, param as object, _transaction, _commandTimeout, commandType: commandType);
        }

        public async Task<T> ExecuteScalarAsync<T>(string sql, dynamic? param = null, CommandType commandType = CommandType.Text)
        {
            return await Connection.ExecuteScalarAsync<T>(sql, param as object, _transaction, _commandTimeout, commandType: commandType);
        }

        public IEnumerable<T> Query<T>(string sql, dynamic? param = null, bool buffered = true, CommandType commandType = CommandType.Text)
        {
            return Connection.Query<T>(sql, param as object, _transaction, buffered, _commandTimeout, commandType: commandType);
        }

        public async Task<T> QueryFirstOrDefaultAsync<T>(string sql, dynamic? param = null, CommandType commandType = CommandType.Text, bool buffered = true)
        {
            return (await Connection.QueryFirstOrDefaultAsync<T>(sql, param as object, transaction: _transaction, commandTimeout: _commandTimeout, commandType: commandType));
        }

        public async Task<T> QueryFirstAsync<T>(string sql, dynamic? param = null, CommandType commandType = CommandType.Text, bool buffered = true)
        {
            return (await Connection.QueryFirstAsync<T>(sql, param as object, transaction: _transaction, commandTimeout: _commandTimeout, commandType: commandType));
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(string sql, dynamic? param = null, CommandType commandType = CommandType.Text, bool buffered = true)
        {
            return (await Connection.QueryAsync<T>(sql, param as object, transaction: _transaction, commandTimeout: _commandTimeout, commandType: commandType)).ToList();
        }

        public async Task<GridReader> QueryMultipleAsync(string sql, dynamic? param = null, CommandType commandType = CommandType.Text, bool buffered = true)
        {
            return await Connection.QueryMultipleAsync(sql, param as object, transaction: _transaction, commandTimeout: _commandTimeout, commandType: commandType);
        }

    }
}
