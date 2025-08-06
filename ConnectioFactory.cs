using MySql.Data.MySqlClient;

public class ConncetionFactoryDB
{
	private readonly string _stringConnection;
	private MySqlConnection _connection;

	public MySqlConnection GetConnection() 
	{
		try
		{
			_connection.Open();
			return _connection;
		}
		catch (Exception ex)
		{
			throw new ArgumentNullException(nameof(_stringConnection) + "Está errada, Erro: " + ex);
		}
	}
	public ConncetionFactoryDB(string stringConnection)
	{
		if (string.IsNullOrEmpty(stringConnection)) 
		{
			throw new ArgumentNullException("Esta string é nula ou vazia");
		}

		_stringConnection = stringConnection;
		_connection = new MySqlConnection(_stringConnection); 
    }
}
