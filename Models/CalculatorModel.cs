using System.ComponentModel.DataAnnotations;

namespace MvcCalculatorLab.Models
{
    public class CalculatorModel
    {
        [Required(ErrorMessage = "Введите первый операнд")]
        [Display(Name = "Операнд 1")]
        public sbyte? Operand1 { get; set; }

        [Required(ErrorMessage = "Введите второй операнд")]
        [Range(0.1, 100.0, ErrorMessage = "Значение должно быть от 0.1 до 100")]
        [Display(Name = "Операнд 2")]
        public double? Operand2 { get; set; }

        [Required(ErrorMessage = "Выберите операцию")]
        [Display(Name = "Операция")]
        public string Operation { get; set; }

        [Display(Name = "Результат")]
        public double Result { get; set; }
    }
}