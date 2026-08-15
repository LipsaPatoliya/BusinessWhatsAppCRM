using System.ComponentModel.DataAnnotations;

namespace BusinessWhatsapp.Models.CommonEnum
{
    public enum TemplateButton
    {
        [Display(Name = "Custome")]
        Custome = 1,
        [Display(Name = "Visit Website")]
        VisitWebsite = 2,
        [Display(Name = "Call On WhatsApp")]
        CallOnWhatsApp = 3,
        [Display(Name = "Call Phone Number")]
        CallPhoneNumber = 4,
        [Display(Name = "Complete Flow")]
        CompleteFlow = 5,
        [Display(Name = "Copy Offer Code")]
        CopyOfferCode = 6,
        [Display(Name = "Shar Contact Info")]
        SharContactInfo = 7,

    }
}
