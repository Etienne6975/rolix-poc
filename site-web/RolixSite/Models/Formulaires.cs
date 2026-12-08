using System.ComponentModel.DataAnnotations;

namespace RolixSite.Models;

public class DemandeDevisForm
{
    [Display(Name = "Prénom")]
    [StringLength(50)]
    public string? Prenom { get; set; }

    [Display(Name = "Nom")]
    [Required(ErrorMessage = "Indiquez votre nom.")]
    [StringLength(50)]
    public string Nom { get; set; } = "";

    [Display(Name = "E-mail")]
    [Required(ErrorMessage = "Indiquez votre e-mail pour que nous puissions vous répondre.")]
    [EmailAddress(ErrorMessage = "Cette adresse e-mail n'est pas valide.")]
    public string Email { get; set; } = "";

    [Display(Name = "Téléphone")]
    [Phone(ErrorMessage = "Ce numéro de téléphone n'est pas valide.")]
    public string? Telephone { get; set; }

    [Display(Name = "Montre")]
    [Required(ErrorMessage = "Choisissez la montre qui vous intéresse.")]
    public Guid? MontreId { get; set; }

    [Display(Name = "Votre message")]
    [StringLength(2000)]
    public string? Message { get; set; }

    /// <summary>Champ piège anti-robot : invisible, doit rester vide.</summary>
    public string? SiteWeb { get; set; }
}

public class DemandeSavForm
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
    [Required(ErrorMessage = "Indiquez votre e-mail : il sert aussi à suivre votre demande.")]
    [EmailAddress(ErrorMessage = "Cette adresse e-mail n'est pas valide.")]
    public string Email { get; set; } = "";

    [Display(Name = "Téléphone")]
    [Phone(ErrorMessage = "Ce numéro de téléphone n'est pas valide.")]
    public string? Telephone { get; set; }

    [Display(Name = "Type de demande")]
    public int TypeDemande { get; set; } = Choix.TypeGarantie;

    [Display(Name = "Modèle")]
    [Required(ErrorMessage = "Choisissez le modèle de votre montre.")]
    public Guid? MontreId { get; set; }

    [Display(Name = "Numéro de série")]
    [Required(ErrorMessage = "Le numéro de série est gravé au dos du boîtier.")]
    [StringLength(40)]
    public string NumeroSerie { get; set; } = "";

    [Display(Name = "Date d'achat")]
    [DataType(DataType.Date)]
    public DateTime? DateAchat { get; set; }

    [Display(Name = "Boutique d'achat")]
    public Guid? BoutiqueId { get; set; }

    [Display(Name = "Décrivez le problème")]
    [Required(ErrorMessage = "Décrivez en quelques mots ce que vous constatez.")]
    [StringLength(2000)]
    public string Description { get; set; } = "";

    public string? SiteWeb { get; set; }
}

public class SuiviForm
{
    [Display(Name = "Numéro de demande")]
    [Required(ErrorMessage = "Indiquez le numéro de votre demande.")]
    public string Numero { get; set; } = "";
}

public record SuiviResultat(
    string Numero,
    string Titre,
    string? Montre,
    DateTime CreeLe,
    bool Cloturee,
    int? PriseEnCharge,
    int? Etape);

/// <summary>US-03 : formulaire « Contactez-nous », ouvert à tous les visiteurs.</summary>
public class ContactForm
{
    public static readonly string[] Sujets =
        ["Une question sur une montre", "Garantie ou réparation", "Rendez-vous en boutique", "Autre demande"];

    [Display(Name = "Prénom")]
    [StringLength(50)]
    public string? Prenom { get; set; }

    [Display(Name = "Nom")]
    [Required(ErrorMessage = "Indiquez votre nom.")]
    [StringLength(50)]
    public string Nom { get; set; } = "";

    [Display(Name = "E-mail")]
    [Required(ErrorMessage = "Indiquez votre e-mail pour que nous puissions vous répondre.")]
    [EmailAddress(ErrorMessage = "Cette adresse e-mail n'est pas valide.")]
    public string Email { get; set; } = "";

    [Display(Name = "Téléphone (facultatif)")]
    [Phone(ErrorMessage = "Ce numéro de téléphone n'est pas valide.")]
    public string? Telephone { get; set; }

    [Display(Name = "Sujet")]
    [Required(ErrorMessage = "Choisissez le sujet de votre message.")]
    public string Sujet { get; set; } = "";

    [Display(Name = "Votre message")]
    [Required(ErrorMessage = "Écrivez votre message.")]
    [StringLength(2000)]
    public string Message { get; set; } = "";

    /// <summary>Champ piège anti-robot : invisible, doit rester vide.</summary>
    public string? SiteWeb { get; set; }
}
