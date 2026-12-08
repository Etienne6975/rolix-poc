using System.ComponentModel.DataAnnotations;

namespace RolixSite.Models;

public class InscriptionForm
{
    [Display(Name = "Prénom")]
    [Required(ErrorMessage = "Indiquez votre prénom.")]
    [StringLength(50)]
    public string Prenom { get; set; } = "";

    [Display(Name = "Nom")]
    [Required(ErrorMessage = "Indiquez votre nom.")]
    [StringLength(50)]
    public string Nom { get; set; } = "";

    [Display(Name = "E-mail")]
    [Required(ErrorMessage = "Indiquez votre e-mail : il sert d'identifiant.")]
    [EmailAddress(ErrorMessage = "Cette adresse e-mail n'est pas valide.")]
    public string Email { get; set; } = "";

    [Display(Name = "Téléphone")]
    [Phone(ErrorMessage = "Ce numéro de téléphone n'est pas valide.")]
    public string? Telephone { get; set; }

    [Display(Name = "Mot de passe")]
    [Required(ErrorMessage = "Choisissez un mot de passe.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
    [DataType(DataType.Password)]
    public string MotDePasse { get; set; } = "";

    [Display(Name = "Confirmer le mot de passe")]
    [Compare(nameof(MotDePasse), ErrorMessage = "Les deux mots de passe ne correspondent pas.")]
    [DataType(DataType.Password)]
    public string Confirmation { get; set; } = "";

    public string? SiteWeb { get; set; }
}

public class ConnexionForm
{
    [Display(Name = "E-mail")]
    [Required(ErrorMessage = "Indiquez votre e-mail.")]
    [EmailAddress(ErrorMessage = "Cette adresse e-mail n'est pas valide.")]
    public string Email { get; set; } = "";

    [Display(Name = "Mot de passe")]
    [Required(ErrorMessage = "Indiquez votre mot de passe.")]
    [DataType(DataType.Password)]
    public string MotDePasse { get; set; } = "";
}

/// <summary>Le compte client du site = une fiche contact du CRM.</summary>
public record ClientCompte(Guid ContactId, string Prenom, string Nom, string Email, string? Telephone, string? EmpreinteMotDePasse)
{
    public string NomComplet => $"{Prenom} {Nom}".Trim();
}

/// <summary>Une ligne de document commercial du client : devis, commande ou facture.</summary>
public record DocumentClient(string Numero, string Nom, string? Statut, string? Montant, DateTime Date);

/// <summary>Une demande de devis faite sur le site (prospect relié au contact).</summary>
public record DemandeDevisClient(string Sujet, string? Montre, string? Statut, DateTime Date);

public record EspaceClient(
    ClientCompte Client,
    IReadOnlyList<SuiviResultat> DemandesSav,
    IReadOnlyList<DemandeDevisClient> DemandesDevis,
    IReadOnlyList<DocumentClient> Devis,
    IReadOnlyList<DocumentClient> Commandes,
    IReadOnlyList<DocumentClient> Factures);

public class CompteExistantException() : Exception("Un compte existe déjà pour cet e-mail.");
