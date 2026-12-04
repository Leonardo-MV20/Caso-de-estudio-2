
using FluentValidation;
using Pedidos.Application.Requests;

namespace Pedidos.Application.Validadores
{
	public class CambiarEstadoOrdenRequestValidator
		: AbstractValidator<CambiarEstadoOrdenRequest>
	{
		public CambiarEstadoOrdenRequestValidator()
		{
			RuleFor(x => x.OrdenId)
				.NotEmpty()
				.WithMessage(
					"El identificador de la orden es obligatorio.");

			RuleFor(x => x.Estado)
				.IsInEnum()
				.WithMessage(
					"El estado seleccionado no es válido.");

			RuleFor(x => x.RowVersion)
				.Must(version => version != null &&
					version.Length == 8)
				.WithMessage(
					"La versión de la orden no es válida.");
		}
	}
}
