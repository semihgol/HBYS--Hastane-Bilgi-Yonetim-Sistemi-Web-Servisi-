using FluentValidation;
using HBYS.Entities;

namespace HBYS.Business.ValidationRules;

public class PatientValidator : AbstractValidator<Patient>
{
    public PatientValidator()
    {
        RuleFor(p => p.FirstName)
            .NotEmpty().WithMessage("İsim alanı boş bırakılamaz.")
            .MinimumLength(2).WithMessage("İsim en az 2 karakter olmalıdır.");

        RuleFor(p => p.LastName)
            .NotEmpty().WithMessage("Soyisim alanı boş bırakılamaz.")
            .MinimumLength(2).WithMessage("Soyisim en az 2 karakter olmalıdır.");
        RuleFor(p => p.IdentityNumber)
            .NotEmpty().WithMessage("Kimlik numarası boş bırakılamaz.")
            .Length(11).WithMessage("Kimlik numarası tam 11 hane olmalıdır.")
            .Matches(@"^[0-9]+$").WithMessage("Kimlik numarası sadece rakamlardan oluşmalıdır.");
        RuleFor(p => p.BirthDate)
            .LessThanOrEqualTo(DateTime.Now).WithMessage("Doğum tarihi bugünden ileri bir tarih olamaz!");

        RuleFor(p => p.Email)
            .EmailAddress().WithMessage("Geçersiz e-posta formatı.")
            .When(p => !string.IsNullOrEmpty(p.Email));
    }
}