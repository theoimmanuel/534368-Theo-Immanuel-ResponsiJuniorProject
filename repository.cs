using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Npgsql;

namespace responsi534368
{
    public class Repository
    {
        private const string DefaultConnString = "Host=localhost; Port=5432; Username=postgres; Password=informatika; Database=responsi-534368";
        private string connString;
        public Repository()
        {
            this.connString = DefaultConnString;
        }
        public Repository(string connString)
        {
            this.connString = connString;
        }
        public class Proyek
        {
            public int ProyekId { get; set; }
            public string ProyekName { get; set; } = string.Empty;
            public string ClientName { get; set; } = string.Empty;
            private int _budget;
            public int Budget
            {
                get => _budget;
                set => _budget = value < 0
                    ? throw new ArgumentException("Budget tidak boleh negatif!")
                    : value;
            }
        }
        public abstract class Developer
        {
            public int DevId { get; set; }
            public int ProyekId { get; set; }
            public string DevName { get; set; } = string.Empty;
            public string StatusKontrak { get; set; } = string.Empty;
            private int _fitur;
            public int Fitur
            {
                get => _fitur;
                set => _fitur = value < 0
                    ? throw new ArgumentException("Banyak fitur tidak boleh negatif!")
                    : value;
            }
            private int _bug;
            public int Bug
            {
                get => _bug;
                set => _bug = value < 0
                    ? throw new ArgumentException("Banyak bug tidak boleh negatif!")
                    : value;
            }
            public virtual int skor { get; set; }
            public virtual int gaji { get; set; }
        }
        public class FullTime : Developer
        {
            public new int DevId { get; set; }
            public new int ProyekId { get; set; }
            public new string DevName { get; set; } = string.Empty;
            public new string StatusKontrak { get; set; } = string.Empty;
            private int _fitur;
            public new int Fitur
            {
                get => _fitur;
                set => _fitur = value < 0
                    ? throw new ArgumentException("Banyak fitur tidak boleh negatif!")
                    : value;
            }
            private int _bug;
            public new int Bug
            {
                get => _bug;
                set => _bug = value < 0
                    ? throw new ArgumentException("Banyak bug tidak boleh negatif!")
                    : value;
            }
            public override int skor
            {
                get
                {
                    if (2 * Bug > Fitur) return 0;
                    return (int)(10 * Fitur - 5 * Bug);
                }
            }
            public override int gaji
            {
                get
                {
                    int budget = new Proyek().Budget;
                    if (5000000 + skor * 20000 > budget) return 0;
                    return (int)(5000000 + skor * 20000);
                }
            }
        }
        public class FreeLance : Developer
        {
            public new int DevId { get; set; }
            public new int ProyekId { get; set; }
            public new string DevName { get; set; } = string.Empty;
            public new string StatusKontrak { get; set; } = string.Empty;
            private int _fitur;
            public new int Fitur
            {
                get => _fitur;
                set => _fitur = value < 0
                    ? throw new ArgumentException("Banyak fitur tidak boleh negatif!")
                    : value;
            }
            private int _bug;
            public new int Bug
            {
                get => _bug;
                set => _bug = value < 0
                    ? throw new ArgumentException("Banyak bug tidak boleh negatif!")
                    : value;
            }
            public override int skor
            {
                get
                {
                    if (2 * Bug > 3 * Fitur) return 0;
                    return (int)(100 * (1 - (double)(2 * Bug/3 * Fitur)));
                }
            }
            public override int gaji
            {
                get
                {
                    int budget = new Proyek().Budget;
                    if (skor >= 80)
                    {
                        if (500000 * Fitur > budget) return 0;
                        return (int)(500000 * Fitur);
                    }
                    else if (skor >= 50)
                    {
                        if (400000 * Fitur > budget) return 0;
                        return (int)(400000 * Fitur);
                    }
                    else
                    {
                        if (250000 * Fitur > budget) return 0;
                        return (int)(250000 * Fitur);
                    }
                }
            }
        }
        public void EstablishConn(string connString)
        {
            try
            {
                this.connString = connString;
                using var conn = new NpgsqlConnection(connString);
                conn.Open();
                MessageBox.Show("Connection to PostgreSQL is successful!", "Connection Succesful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to connect to PostgreSQL! " + ex.Message, "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void EstablishConn()
        {
            try
            {
                this.connString = DefaultConnString;
                using var conn = new NpgsqlConnection(connString);
                conn.Open();
                MessageBox.Show("Connection to PostgreSQL is successful!", "Connection Succesful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to connect to PostgreSQL! " + ex.Message, "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public NpgsqlConnection CreateOpenConnection()
        {
            using var connection = new NpgsqlConnection(this.connString);
            connection.Open();
            return connection;
        }
    }

}