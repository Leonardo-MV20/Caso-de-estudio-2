
using FluentValidation;
using Pedidos.Application.Requests;

namespace Pedidos.Application.Validadores
{
	public class EnviarOrdenRequestValidator
		: AbstractValidator<EnviarOrdenRequest>
	{
		public EnviarOrdenRequestValidator()
		{
			RuleFor(x => x.OrdenId)
				.NotEmpty()
				.WithMessage(
					"El identificador de la orden es obligatorio.");

			RuleFor(x => x.NumeroRastreo)
				.NotEmpty()
				.WithMessage(
					"El número de rastreo es obligatorio.")
				.Length(6, 50)
				.WithMessage(
					"El número de rastreo debe tener entre 6 y 50 caracteres.");

			RuleFor(x => x.RowVersion)
				.Must(version => version != null &&
					version.Length == 8)
				.WithMessage(
					"La versión de la orden no es válida.");
		}
	}
}
