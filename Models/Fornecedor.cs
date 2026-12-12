namespace LHPet.Models;

public class Fornecedor
{
    /* Atributos de Fornecedor e seus getters e setters correspondentes */
    public int Id { get; set; }
    public string? Nome { get; set; }
    public string? Cnpj { get; set; }
    public string? Email { get; set; }

    /* Construtor padrão para Model Binding em formulários MVC */
    public Fornecedor()
    {
    }

    /* Construtor do model Fornecedor com os parâmetros exigidos na criação das instâncias */
    public Fornecedor(int id, string nome, string cnpj, string email)
    {
        this.Id = id;
        this.Nome = nome;
        this.Cnpj = cnpj;
        this.Email = email;
    }
}
