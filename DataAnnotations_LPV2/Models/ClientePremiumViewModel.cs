using System.ComponentModel.DataAnnotations;

namespace DataAnnotations_LPV2.Models;

public class ClientePremiumViewModel
{
    public int Id { get; set; }
    
    [Display(Name = "Nome do Cliente")]
    [Required(ErrorMessage = "O Nome completo é obrigatório")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "O Nome Completo deve ter entre 5 e 100 caracteres")]
    public string NomeCompleto { get; set; }
    
    [Display(Name = "Data de Nascimento")]
    [Required(ErrorMessage = "A Data de Nascimento é obrigatória")]
    [DataType(DataType.Date)]
    public DateTime DataNascimento { get; set; }
    
    [Display(Name = "CPF")]
    [Required(ErrorMessage = "O CPF é obrigatório")]
    [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", 
        ErrorMessage = "Digite o CPF no formato 000.000.000-00")]
    public string Cpf { get; set; }
    
    [Display(Name = "Telefone/Celular")]
    [Required(ErrorMessage = "O Telefone/Celular é obrigatório")]
    [RegularExpression(@"^\(\d{2}\) \d{5}-\d{4}$",
        ErrorMessage = "Digite o telefone no formato (00) 00000-0000")]
    [Phone(ErrorMessage = "Informe um número de telefone válido.")]
    public string TelefoneCelular { get; set; }
    
    [Display(Name = "Perfil do LinkedIn")]
    [Url(ErrorMessage = "Informe uma URL válida")]
    public string UrlPerfilLinkedIn { get; set; }
    
    [Display(Name = "Renda Mensal")]
    [Required(ErrorMessage = "A Renda mensal é obrigatória")]
    [Range(3000, 1000000, ErrorMessage = "A renda deve estar entre R$ 3.000,00 e R$ 1.000.000,00")]
    [DataType(DataType.Currency)]
    public decimal RendaMensal { get; set; }
    
    [Display(Name = "N° Cartão de Crédito")]
    [Required(ErrorMessage = "O Número do cartão de crédito é obrigatório")]
    [CreditCard(ErrorMessage = "Informe um número de cartão de crédito válido")]
    public string NumeroCartaoCredito { get; set; }
    
    [Display(Name = "Senha")]
    [Required(ErrorMessage = "A senha é obrigatória")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$",
        ErrorMessage = "A senha deve conter no mínimo 8 caracteres, " +
                       "incluindo letra maiúscula, minúscula, número e caractere especial")]
    [DataType(DataType.Password)]
    public string SenhaAcesso { get; set; }
    
    [Display(Name = "Confirmar Senha")]
    [Required(ErrorMessage = "Confirmar a senha é obrigatório")]
    [DataType(DataType.Password)]
    [Compare("SenhaAcesso", ErrorMessage = "As senhas não coincidem")]
    public string ConfirmarSenhaAcesso { get; set; }
    
}