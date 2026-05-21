//Esta classe armazena os dados do cliente com seus respectivos Getters e Setters dentro da pasta MercadoSeuZe.Modelo

public class Cliente
{
    // Atributos baseados nos campos do formulário (Nome, Estado Civil, Sexo)
    public int Id { get; set; }
    public string Nome { get; set; }
    public string EstadoCivil { get; set; }
    public string Sexo { get; set; }
}

// Classe de Conexão utilizando MySQL.Data 
public class Conexao
{
    public static MySqlConnection ObterConexao()
    {
        // Configuração da conexão com o banco de dados MySQL
        string strConn = "Server=localhost;Database=mercadinho;Uid=root;Pwd=;";
        MySqlConnection conn = new MySqlConnection(strConn);
        conn.Open();
        return conn;
    }
}

// Classe de persistência para o Cliente
public class ClienteDao
{
    // Método para carregar dados no Grid com paginação e filtro
    public void MostraTodos(DataGridView dgrid, string textoAPesquisar, int pagina, 
                            Label lblTotalPaginas, Label lblPaginaAtual, Label lblTotalLinhas)
    {
        // Utiliza MySqlDataAdapter e DataTable para memória 
        // Lógica de paginação e filtro (LIKE %texto%) é aplicada aqui
        // Adiciona colunas de 'Alterar' e 'Excluir' via código
    }

    // Métodos de Navegação
    public void Primeiro() { /* Lógica para primeira página */ }
    public void Anterior() { /* Lógica para página anterior */ }
    public void Proximo() { /* Lógica para próxima página */ }
    public void Ultimo() { /* Lógica para última página */ }

    // Método para exclusão de registro [10, 11]
    public void ExcluirCliente(int id)
    {
        // Comando SQL: DELETE FROM cliente WHERE id = @id 
    }
}
3. Camada de Apresentação (PL - Formulários)
Integração da interface com a lógica de negócio e dados
.
Formulário de Cadastro (Frm_CadastraCliente):
// Evento de clique do botão cadastrar 
private void Btn_CadastrarCliente_Click(object sender, EventArgs e)
{
    Cliente novoCliente = new Cliente();
    novoCliente.Nome = Txt_Nome.Text;
    novoCliente.EstadoCivil = Cmb_EstadoCivil.Text;
    novoCliente.Sexo = Rad_Masculino.Checked ? "M" : "F";

    // Chama validação da BLL antes de salvar
    if (Valida(novoCliente)) {
        // Envia para o ClienteDao salvar no banco 
    }
}
Formulário de Pesquisa (Frm_PesquisaCliente):
public partial class Frm_PesquisaCliente : Form
{
    ClienteDao clienteDao = new ClienteDao(); 

    private void Frm_PesquisaCliente_Load(object sender, EventArgs e)
    {
        // Carrega o Grid ao abrir o form
        clienteDao.MostraTodos(DGrid_View, "", 1, lblTotalPag, lblPagAtual, lblTotalLin);
    }

    // Filtro dinâmico conforme o usuário digita
    private void Txt_Pesquisa_TextChanged(object sender, EventArgs e)
    {
        clienteDao.MostraTodos(DGrid_View, Txt_Pesquisa.Text, 1, ...);
    }

    // Identifica clique nas colunas de Alterar ou Excluir
    private void DGrid_View_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (DGrid_View.Columns[e.ColumnIndex].Name == "Excluir")
        {
            int id = Convert.ToInt32(DGrid_View.Rows[e.RowIndex].Cells["Id"].Value);
            clienteDao.ExcluirCliente(id); 
        }
    }
}
