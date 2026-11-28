using System;
using System.Collections.Generic;
using System.Linq;

namespace LogoCalculator.Core.Ldpa
{
    /// <summary>
    /// Расчёт геометрии логопериодической дипольной антенны.
    /// </summary>
    public class LdpaCalculator
    {
        private const double SpeedOfLightMmPerSec = 299_792_458_000.0;

        public LdpaResult Calculate(LdpaInputParameters input)
        {
            ValidateInput(input);

            double firstElementLengthMm =
                CalculateFirstElementLengthMm(input);

            var result = new LdpaResult();

            result.Elements.AddRange(
                CreateElements(
                    input,
                    firstElementLengthMm));

            FillResultSummary(
                input,
                result);

            AddWarnings(
                input,
                result);

            return result;
        }

        // ---------------------------------------------------------
        // VALIDATION
        // ---------------------------------------------------------

        private static void ValidateInput(LdpaInputParameters input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            if (input.MinFrequencyMHz <= 0)
                throw new ArgumentException(
                    "Минимальная частота должна быть больше 0.");

            if (input.MaxFrequencyMHz <= 0)
                throw new ArgumentException(
                    "Максимальная частота должна быть больше 0.");

            if (input.MaxFrequencyMHz <= input.MinFrequencyMHz)
                throw new ArgumentException(
                    "Максимальная частота должна быть больше минимальной.");

            if (input.ElementCount < 2)
                throw new ArgumentException(
                    "Количество элементов должно быть не меньше 2.");

            if (input.Tau <= 0 || input.Tau >= 1)
                throw new ArgumentException(
                    "Tau должен находиться в диапазоне 0 < Tau < 1.");

            if (input.Sigma <= 0)
                throw new ArgumentException(
                    "Sigma должна быть больше 0.");

            if (input.VelocityFactor <= 0 ||
                input.VelocityFactor > 1)
            {
                throw new ArgumentException(
                    "Коэффициент укорочения должен находиться в диапазоне 0 < K <= 1.");
            }

            if (input.ElementWidthRatio <= 0)
                throw new ArgumentException(
                    "Коэффициент ширины элемента должен быть больше 0.");

            if (input.MinElementWidthMm < 0)
                throw new ArgumentException(
                    "Минимальная ширина элемента не может быть отрицательной.");

            if (input.MaxElementWidthMm > 0 &&
                input.MaxElementWidthMm < input.MinElementWidthMm)
            {
                throw new ArgumentException(
                    "Максимальная ширина элемента не может быть меньше минимальной.");
            }
        }

        // ---------------------------------------------------------
        // FIRST ELEMENT
        // ---------------------------------------------------------

        private static double CalculateFirstElementLengthMm(
            LdpaInputParameters input)
        {
            double frequencyHz =
                input.MinFrequencyMHz * 1_000_000.0;

            double wavelengthMm =
                SpeedOfLightMmPerSec / frequencyHz;

            // Полуволновой диполь с коэффициентом укорочения.
            return
                wavelengthMm *
                0.5 *
                input.VelocityFactor;
        }

        // ---------------------------------------------------------
        // ELEMENTS
        // ---------------------------------------------------------

        private static List<LdpaElement> CreateElements(
            LdpaInputParameters input,
            double firstElementLengthMm)
        {
            var elements =
                new List<LdpaElement>();

            double xCenterMm = 0.0;

            for (int index = 0;
                 index < input.ElementCount;
                 index++)
            {
                LdpaElement element =
                    CreateElement(
                        input,
                        firstElementLengthMm,
                        index,
                        xCenterMm);

                elements.Add(element);

                xCenterMm +=
                    element.SpacingToNextMm;
            }

            return elements;
        }

        private static LdpaElement CreateElement(
            LdpaInputParameters input,
            double firstElementLengthMm,
            int index,
            double xCenterMm)
        {
            double scale =
                Math.Pow(
                    input.Tau,
                    index);

            double fullLengthMm =
                firstElementLengthMm *
                scale;

            double armLengthMm =
                fullLengthMm / 2.0;

            double frequencyMHz =
                CalculateFrequencyMHz(
                    input.MinFrequencyMHz,
                    input.Tau,
                    index);

            double spacingToNextMm =
                index < input.ElementCount - 1
                    ? CalculateSpacingToNextMm(
                        fullLengthMm,
                        input.Sigma)
                    : 0.0;

            double widthMm =
                CalculateElementWidthMm(
                    input,
                    fullLengthMm,
                    index);

            return new LdpaElement
            {
                Index = index + 1,
                FrequencyMHz = frequencyMHz,
                FullLengthMm = fullLengthMm,
                ArmLengthMm = armLengthMm,
                WidthMm = widthMm,
                SpacingToNextMm = spacingToNextMm,
                XCenterMm = xCenterMm,

                // Criss-Cross:
                // соседние элементы подключаются с переменой фазы.
                IsPhaseReversed =
                    index % 2 != 0
            };
        }

        // ---------------------------------------------------------
        // FREQUENCY
        // ---------------------------------------------------------

        private static double CalculateFrequencyMHz(
            double firstFrequencyMHz,
            double tau,
            int index)
        {
            return
                firstFrequencyMHz /
                Math.Pow(
                    tau,
                    index);
        }

        // ---------------------------------------------------------
        // SPACING
        // ---------------------------------------------------------

        private static double CalculateSpacingToNextMm(
            double fullLengthMm,
            double sigma)
        {
            /*
             * В принятой модели:
             *
             * sigma = spacing / (2 * L)
             *
             * где L здесь используется как полная длина диполя
             * в текущей реализации калькулятора.
             */
            return
                2.0 *
                sigma *
                fullLengthMm;
        }

        // ---------------------------------------------------------
        // ELEMENT WIDTH
        // ---------------------------------------------------------

        private static double CalculateElementWidthMm(
            LdpaInputParameters input,
            double fullLengthMm,
            int index)
        {
            double widthMm;

            /*
             * Не ссылаемся здесь на конкретное имя enum-типа,
             * чтобы сохранить совместимость с существующим WidthMode.
             */
            string widthMode =
                input.WidthMode.ToString();

            switch (widthMode)
            {
                case "Constant":

                    /*
                     * Для постоянной ширины используем заданный
                     * конструктивный максимум как фиксированную ширину.
                     */
                    widthMm =
                        input.MaxElementWidthMm > 0
                            ? input.MaxElementWidthMm
                            : fullLengthMm *
                              input.ElementWidthRatio;

                    break;

                case "ScaledByTau":

                    /*
                     * Начальная ширина пропорциональна первому элементу,
                     * дальше масштабируется тем же Tau.
                     */
                    double firstWidthMm =
                        (fullLengthMm /
                         Math.Pow(input.Tau, index)) *
                        input.ElementWidthRatio;

                    widthMm =
                        firstWidthMm *
                        Math.Pow(
                            input.Tau,
                            index);

                    break;

                case "Custom":

                    // Пока custom работает как proportional.
                    widthMm =
                        fullLengthMm *
                        input.ElementWidthRatio;

                    break;

                case "Proportional":
                default:

                    widthMm =
                        fullLengthMm *
                        input.ElementWidthRatio;

                    break;
            }

            /*
             * ВАЖНАЯ ПОСЛЕДНЯЯ ПРАВКА.
             *
             * Раньше здесь было:
             *
             * return Math.Clamp(
             *     widthMm,
             *     input.MinElementWidthMm,
             *     input.MaxElementWidthMm);
             *
             * Это ломало геометрическое подобие:
             * после достижения 2 мм все следующие диполи
             * становились одинаковой ширины.
             *
             * Теперь возвращаем настоящую расчётную ширину.
             * Технологические ограничения проверяются
             * только через Warnings.
             */

            return widthMm;
        }

        // ---------------------------------------------------------
        // RESULT SUMMARY
        // ---------------------------------------------------------

        private static void FillResultSummary(
            LdpaInputParameters input,
            LdpaResult result)
        {
            if (result.Elements.Count == 0)
                return;

            result.LongestElementLengthMm =
                result.Elements.Max(
                    element =>
                        element.FullLengthMm);

            result.ShortestElementLengthMm =
                result.Elements.Min(
                    element =>
                        element.FullLengthMm);

            result.TotalWidthMm =
                result.LongestElementLengthMm;

            /*
             * Пока сохраняем существующую логику:
             * длина определяется координатой центра
             * последнего элемента.
             *
             * Позже отдельно поправим вычисление
             * полного габарита по крайним точкам.
             */
            result.TotalLengthMm =
                result.Elements.Last().XCenterMm;

            result.AlphaDeg =
                CalculateAlphaDeg(
                    input.Tau,
                    input.Sigma);

            result.ApexAngleDeg =
                result.AlphaDeg * 2.0;
        }

        // ---------------------------------------------------------
        // ANGLE
        // ---------------------------------------------------------

        private static double CalculateAlphaDeg(
            double tau,
            double sigma)
        {
            /*
             * tan(alpha) =
             * (1 - tau) / (4 * sigma)
             */

            double alphaRad =
                Math.Atan(
                    (1.0 - tau) /
                    (4.0 * sigma));

            return
                alphaRad *
                180.0 /
                Math.PI;
        }

        // ---------------------------------------------------------
        // WARNINGS
        // ---------------------------------------------------------

        private static void AddWarnings(
            LdpaInputParameters input,
            LdpaResult result)
        {
            if (result.Elements.Count == 0)
                return;

            double highestFrequencyMHz =
                result.Elements.Max(
                    element =>
                        element.FrequencyMHz);

            if (highestFrequencyMHz <
                input.MaxFrequencyMHz)
            {
                result.Warnings.Add(
                    $"Расчётная верхняя частота " +
                    $"{highestFrequencyMHz:F2} МГц " +
                    $"не достигает заданных " +
                    $"{input.MaxFrequencyMHz:F2} МГц.");
            }

            foreach (LdpaElement element
                     in result.Elements)
            {
                /*
                 * Теперь технологический минимум
                 * НЕ МЕНЯЕТ геометрию.
                 */
                if (input.MinElementWidthMm > 0 &&
                    element.WidthMm <
                    input.MinElementWidthMm)
                {
                    result.Warnings.Add(
                        $"Элемент №{element.Index}: " +
                        $"расчётная ширина " +
                        $"{element.WidthMm:F2} мм меньше " +
                        $"технологического минимума " +
                        $"{input.MinElementWidthMm:F2} мм.");
                }

                if (input.MaxElementWidthMm > 0 &&
                    element.WidthMm >
                    input.MaxElementWidthMm)
                {
                    result.Warnings.Add(
                        $"Элемент №{element.Index}: " +
                        $"расчётная ширина " +
                        $"{element.WidthMm:F2} мм больше " +
                        $"заданного максимума " +
                        $"{input.MaxElementWidthMm:F2} мм.");
                }
            }
        }
    }
}