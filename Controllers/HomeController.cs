using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHPet.Models;

namespace LHPet.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    // Armazenamento em memória (substituído por banco de dados na próxima fase)
    private static readonly List<Cliente> _clientes = InicializarClientes();
    private static readonly List<Fornecedor> _fornecedores = InicializarFornecedores();

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    private static List<Cliente> InicializarClientes()
    {
        Cliente cliente1 = new Cliente(01, "Arthur A. Ferreira", "857.032.950-41", "arthur.antunes@sp.senai.br", "Madruga");
        Cliente cliente2 = new Cliente(02, "William Henry Gates III", "039.618.250-09", "bill@microsoft.com", "Bug");
        Cliente cliente3 = new Cliente(03, "Ada Lovelace", "800.777.920-50", "ada@ada.language.com", "Byron");
        Cliente cliente4 = new Cliente(04, "Linus Torvalds", "933.622.400-03", "torvalds@osdl.org", "Pinguim");
        Cliente cliente5 = new Cliente(05, "Grace Hopper", "911.702.988-00", "grace.hopper@cobol.com", "Loboc");

        List<Cliente> listaClientes = new List<Cliente>();
        listaClientes.Add(cliente1);
        listaClientes.Add(cliente2);
        listaClientes.Add(cliente3);
        listaClientes.Add(cliente4);
        listaClientes.Add(cliente5);

        return listaClientes;
    }

    private static List<Fornecedor> InicializarFornecedores()
    {
        Fornecedor fornecedor1 = new Fornecedor(01, "C# PET S/A", "14.182.102/0001-80", "c-sharp@pet.org");
        Fornecedor fornecedor2 = new Fornecedor(02, "Ctrl Alt Dog", "15.836.698/0001-57", "ctrl@alt.dog.br");
        Fornecedor fornecedor3 = new Fornecedor(03, "BootsPet INC", "40.810.224/0001-83", "boots.pet@gatomania.us");
        Fornecedor fornecedor4 = new Fornecedor(04, "Tik Tok Dogs", "87.945.350/0001-09", "noisnamidia@tiktokdogs.uk");
        Fornecedor fornecedor5 = new Fornecedor(05, "Bifinho Forever", "18.760.614/0001-37", "contato@bff.us");

        List<Fornecedor> listaFornecedores = new List<Fornecedor>();
        listaFornecedores.Add(fornecedor1);
        listaFornecedores.Add(fornecedor2);
        listaFornecedores.Add(fornecedor3);
        listaFornecedores.Add(fornecedor4);
        listaFornecedores.Add(fornecedor5);

        return listaFornecedores;
    }

    public IActionResult Index()
    {
        List<Cliente> listaClientes = _clientes;
        ViewBag.listaClientes = listaClientes;

        List<Fornecedor> listaFornecedores = _fornecedores;
        ViewBag.listaFornecedores = listaFornecedores;

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CadastrarCliente(string nome, string cpf, string email, string paciente)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(cpf) ||
            string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(paciente))
        {
            TempData["Erro"] = "Preencha todos os campos para cadastrar o cliente.";
            return RedirectToAction(nameof(Index));
        }

        int proximoId = _clientes.Count > 0 ? _clientes.Max(c => c.Id) + 1 : 1;
        _clientes.Add(new Cliente(proximoId, nome.Trim(), cpf.Trim(), email.Trim(), paciente.Trim()));
        TempData["Sucesso"] = $"Cliente \"{nome.Trim()}\" (pet: {paciente.Trim()}) cadastrado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoverCliente(int id)
    {
        var cliente = _clientes.FirstOrDefault(c => c.Id == id);
        if (cliente != null)
        {
            _clientes.Remove(cliente);
            TempData["Sucesso"] = $"Cliente \"{cliente.Nome}\" removido da lista.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CadastrarFornecedor(string nome, string cnpj, string email)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(cnpj) || string.IsNullOrWhiteSpace(email))
        {
            TempData["Erro"] = "Preencha todos os campos para cadastrar o fornecedor.";
            return RedirectToAction(nameof(Index));
        }

        int proximoId = _fornecedores.Count > 0 ? _fornecedores.Max(f => f.Id) + 1 : 1;
        _fornecedores.Add(new Fornecedor(proximoId, nome.Trim(), cnpj.Trim(), email.Trim()));
        TempData["Sucesso"] = $"Fornecedor \"{nome.Trim()}\" cadastrado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoverFornecedor(int id)
    {
        var fornecedor = _fornecedores.FirstOrDefault(f => f.Id == id);
        if (fornecedor != null)
        {
            _fornecedores.Remove(fornecedor);
            TempData["Sucesso"] = $"Fornecedor \"{fornecedor.Nome}\" removido da lista.";
        }
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
