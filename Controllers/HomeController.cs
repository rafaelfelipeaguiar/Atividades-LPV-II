using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TechStore.Models;

namespace TechStore.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // Lista de produtos mockados (simulados) para desenvolvimento
    private List<ProdutoLojaViewModel> ObterProdutosMockados()
    {
        return new List<ProdutoLojaViewModel>
        {
            new ProdutoLojaViewModel
            {
                Id = 1,
                NomeProduto = "Notebook Gamer Dell G15",
                Descricao = "Notebook Dell G15 com processador Intel Core i7, 16GB RAM, SSD 512GB, GeForce RTX 3060, tela 15.6\" Full HD 120Hz. Ideal para jogos e trabalho pesado.",
                Preco = 4500.00m,
                PossuiEstoque = true
            },
            new ProdutoLojaViewModel
            {
                Id = 2,
                NomeProduto = "Mouse Gamer Logitech G502",
                Descricao = "Mouse gamer com sensor HERO 25K, 11 botões programáveis, sistema de pesos ajustável e RGB personalizável. Perfeito para jogadores profissionais.",
                Preco = 350.00m,
                PossuiEstoque = true
            },
            new ProdutoLojaViewModel
            {
                Id = 3,
                NomeProduto = "Teclado Mecânico Razer BlackWidow",
                Descricao = "Teclado mecânico com switches Green, iluminação RGB Chroma, repouso para pulso magnético e teclas programáveis.",
                Preco = 899.00m,
                PossuiEstoque = false  // ESGOTADO!
            },
            new ProdutoLojaViewModel
            {
                Id = 4,
                NomeProduto = "Monitor LG UltraWide 34\"",
                Descricao = "Monitor ultrawide 34 polegadas, resolução 2560x1080, IPS, 75Hz, FreeSync. Ideal para multitarefas e produtividade.",
                Preco = 1899.00m,
                PossuiEstoque = true
            },
            new ProdutoLojaViewModel
            {
                Id = 5,
                NomeProduto = "Headset HyperX Cloud II",
                Descricao = "Headset gamer com som surround 7.1, microfone com cancelamento de ruído, almofadas confortáveis e estrutura em alumínio.",
                Preco = 599.00m,
                PossuiEstoque = false  // ESGOTADO!
            },
            new ProdutoLojaViewModel
            {
                Id = 6,
                NomeProduto = "SSD Samsung 1TB NVMe",
                Descricao = "SSD NVMe M.2 com velocidade de leitura de até 7000MB/s, ideal para gamers e criadores de conteúdo.",
                Preco = 750.00m,
                PossuiEstoque = true
            }
        };
    }

    public IActionResult Index()
    {
        var produtos = ObterProdutosMockados();
        return View(produtos);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult ProdutoDetalhe(int? id)
    {
        var produtos = ObterProdutosMockados();
        var produto = produtos.FirstOrDefault(p => p.Id == (id ?? 1));
        
        if (produto == null)
        {
            return NotFound();
        }

        return View(produto);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
