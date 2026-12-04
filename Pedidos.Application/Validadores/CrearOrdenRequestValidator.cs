
using FluentValidation;
using Pedidos.Application.Requests;

namespace Pedidos.Application.Validadores
{
	public class CrearOrdenRequestValidator
		: AbstractValidator<CrearOrdenRequest>
	{
		public CrearOrdenRequestValidator()
		{
			RuleFor(x => x.ClienteNombre)
				.NotEmpty()
				.WithMessage("El nombre del cliente es obligatorio.")
				.Must(nombre => nombre != null &&
					nombre.Trim().Length >= 3 &&
					nombre.Trim().Length <= 120)
				.WithMessage(
					"El nombre debe tener entre 3 y 120 caracteres.");

			RuleFor(x => x.DireccionEntrega)
				.NotEmpty()
				.WithMessage("La dirección es obligatoria.")
				.Must(direccion => direccion != null &&
					direccion.Trim().Length >= 10 &&
					direccion.Trim().Length <= 250)
				.WithMessage(
					"La dirección debe tener entre 10 y 250 caracteres.");

			RuleFor(x => x.Detalles)
				.NotEmpty()
				.WithMessage(
					"Debe agregar al menos un producto.");

			RuleForEach(x => x.Detalles)
				.NotNull()
				.WithMessage("El detalle es obligatorio.");

			RuleForEach(x => x.Detalles)
				.ChildRules(detalle =>
				{
					detalle.RuleFor(x => x.Producto)
						.NotEmpty()
						.WithMessage(
							"El nombre del producto es obligatorio.");

					detalle.RuleFor(x => x.Cantidad)
						.InclusiveBetween(1, 99)
						.WithMessage(
							"La cantidad debe estar entre 1 y 99.");
				});
		}
	}
}
