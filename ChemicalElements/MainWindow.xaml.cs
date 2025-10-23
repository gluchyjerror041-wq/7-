using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ChemicalElements
{
    public partial class MainWindow : Window
    {
        private List<ChemicalElement> allElements = new List<ChemicalElement>();

        public MainWindow()
        {
            InitializeComponent();
            LoadElements();
        }

        private void LoadElements()
        {
            try
            {
                // 1 период
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 1,
                    Symbol = "H",
                    Name = "Водород",
                    AtomicMass = 1.008,
                    Group = "1",
                    Period = "1",
                    Category = "Неметаллы",
                    ElectronConfiguration = "1s¹",
                    Electronegativity = 2.20,
                    MeltingPoint = -259.16,
                    BoilingPoint = -252.87,
                    DiscoveryYear = "1766",
                    Discoverer = "Генри Кавендиш"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 2,
                    Symbol = "He",
                    Name = "Гелий",
                    AtomicMass = 4.0026,
                    Group = "18",
                    Period = "1",
                    Category = "Благородные газы",
                    ElectronConfiguration = "1s²",
                    MeltingPoint = -272.2,
                    BoilingPoint = -268.93,
                    DiscoveryYear = "1868",
                    Discoverer = "Пьер Жансен, Джозеф Норман Локьер"
                });

                // 2 период
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 3,
                    Symbol = "Li",
                    Name = "Литий",
                    AtomicMass = 6.94,
                    Group = "1",
                    Period = "2",
                    Category = "Щелочные металлы",
                    ElectronConfiguration = "[He] 2s¹",
                    Electronegativity = 0.98,
                    MeltingPoint = 180.5,
                    BoilingPoint = 1342,
                    DiscoveryYear = "1817",
                    Discoverer = "Йохан Август Арфведсон"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 4,
                    Symbol = "Be",
                    Name = "Бериллий",
                    AtomicMass = 9.012,
                    Group = "2",
                    Period = "2",
                    Category = "Щелочноземельные металлы",
                    ElectronConfiguration = "[He] 2s²",
                    Electronegativity = 1.57,
                    MeltingPoint = 1287,
                    BoilingPoint = 2470,
                    DiscoveryYear = "1798",
                    Discoverer = "Луи Никола Воклен"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 5,
                    Symbol = "B",
                    Name = "Бор",
                    AtomicMass = 10.81,
                    Group = "13",
                    Period = "2",
                    Category = "Металлоиды",
                    ElectronConfiguration = "[He] 2s² 2p¹",
                    Electronegativity = 2.04,
                    MeltingPoint = 2076,
                    BoilingPoint = 3927,
                    DiscoveryYear = "1808",
                    Discoverer = "Жозеф Луи Гей-Люссак, Луи Жак Тенар"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 6,
                    Symbol = "C",
                    Name = "Углерод",
                    AtomicMass = 12.011,
                    Group = "14",
                    Period = "2",
                    Category = "Неметаллы",
                    ElectronConfiguration = "[He] 2s² 2p²",
                    Electronegativity = 2.55,
                    MeltingPoint = 3550,
                    BoilingPoint = 4027,
                    DiscoveryYear = "Древность",
                    Discoverer = "Известен с древности"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 7,
                    Symbol = "N",
                    Name = "Азот",
                    AtomicMass = 14.007,
                    Group = "15",
                    Period = "2",
                    Category = "Неметаллы",
                    ElectronConfiguration = "[He] 2s² 2p³",
                    Electronegativity = 3.04,
                    MeltingPoint = -210.1,
                    BoilingPoint = -195.8,
                    DiscoveryYear = "1772",
                    Discoverer = "Даниэль Резерфорд"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 8,
                    Symbol = "O",
                    Name = "Кислород",
                    AtomicMass = 15.999,
                    Group = "16",
                    Period = "2",
                    Category = "Неметаллы",
                    ElectronConfiguration = "[He] 2s² 2p⁴",
                    Electronegativity = 3.44,
                    MeltingPoint = -218.8,
                    BoilingPoint = -183,
                    DiscoveryYear = "1774",
                    Discoverer = "Джозеф Пристли, Карл Шееле"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 9,
                    Symbol = "F",
                    Name = "Фтор",
                    AtomicMass = 18.998,
                    Group = "17",
                    Period = "2",
                    Category = "Галогены",
                    ElectronConfiguration = "[He] 2s² 2p⁵",
                    Electronegativity = 3.98,
                    MeltingPoint = -219.7,
                    BoilingPoint = -188.1,
                    DiscoveryYear = "1886",
                    Discoverer = "Анри Муассан"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 10,
                    Symbol = "Ne",
                    Name = "Неон",
                    AtomicMass = 20.180,
                    Group = "18",
                    Period = "2",
                    Category = "Благородные газы",
                    ElectronConfiguration = "[He] 2s² 2p⁶",
                    MeltingPoint = -248.6,
                    BoilingPoint = -246.1,
                    DiscoveryYear = "1898",
                    Discoverer = "Уильям Рамзай, Моррис Траверс"
                });

                // 3 период
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 11,
                    Symbol = "Na",
                    Name = "Натрий",
                    AtomicMass = 22.990,
                    Group = "1",
                    Period = "3",
                    Category = "Щелочные металлы",
                    ElectronConfiguration = "[Ne] 3s¹",
                    Electronegativity = 0.93,
                    MeltingPoint = 97.72,
                    BoilingPoint = 883,
                    DiscoveryYear = "1807",
                    Discoverer = "Хэмфри Дэви"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 12,
                    Symbol = "Mg",
                    Name = "Магний",
                    AtomicMass = 24.305,
                    Group = "2",
                    Period = "3",
                    Category = "Щелочноземельные металлы",
                    ElectronConfiguration = "[Ne] 3s²",
                    Electronegativity = 1.31,
                    MeltingPoint = 650,
                    BoilingPoint = 1090,
                    DiscoveryYear = "1755",
                    Discoverer = "Джозеф Блэк"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 13,
                    Symbol = "Al",
                    Name = "Алюминий",
                    AtomicMass = 26.982,
                    Group = "13",
                    Period = "3",
                    Category = "Постпереходные металлы",
                    ElectronConfiguration = "[Ne] 3s² 3p¹",
                    Electronegativity = 1.61,
                    MeltingPoint = 660.3,
                    BoilingPoint = 2519,
                    DiscoveryYear = "1825",
                    Discoverer = "Ханс Кристиан Эрстед"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 14,
                    Symbol = "Si",
                    Name = "Кремний",
                    AtomicMass = 28.085,
                    Group = "14",
                    Period = "3",
                    Category = "Металлоиды",
                    ElectronConfiguration = "[Ne] 3s² 3p²",
                    Electronegativity = 1.90,
                    MeltingPoint = 1414,
                    BoilingPoint = 3265,
                    DiscoveryYear = "1824",
                    Discoverer = "Йёнс Якоб Берцелиус"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 15,
                    Symbol = "P",
                    Name = "Фосфор",
                    AtomicMass = 30.974,
                    Group = "15",
                    Period = "3",
                    Category = "Неметаллы",
                    ElectronConfiguration = "[Ne] 3s² 3p³",
                    Electronegativity = 2.19,
                    MeltingPoint = 44.2,
                    BoilingPoint = 280.5,
                    DiscoveryYear = "1669",
                    Discoverer = "Хенниг Бранд"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 16,
                    Symbol = "S",
                    Name = "Сера",
                    AtomicMass = 32.06,
                    Group = "16",
                    Period = "3",
                    Category = "Неметаллы",
                    ElectronConfiguration = "[Ne] 3s² 3p⁴",
                    Electronegativity = 2.58,
                    MeltingPoint = 115.2,
                    BoilingPoint = 444.6,
                    DiscoveryYear = "Древность",
                    Discoverer = "Известна с древности"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 17,
                    Symbol = "Cl",
                    Name = "Хлор",
                    AtomicMass = 35.45,
                    Group = "17",
                    Period = "3",
                    Category = "Галогены",
                    ElectronConfiguration = "[Ne] 3s² 3p⁵",
                    Electronegativity = 3.16,
                    MeltingPoint = -101.5,
                    BoilingPoint = -34.04,
                    DiscoveryYear = "1774",
                    Discoverer = "Карл Вильгельм Шееле"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 18,
                    Symbol = "Ar",
                    Name = "Аргон",
                    AtomicMass = 39.95,
                    Group = "18",
                    Period = "3",
                    Category = "Благородные газы",
                    ElectronConfiguration = "[Ne] 3s² 3p⁶",
                    MeltingPoint = -189.3,
                    BoilingPoint = -185.8,
                    DiscoveryYear = "1894",
                    Discoverer = "Джон Уильям Стретт, Уильям Рамзай"
                });

                // 4 период
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 19,
                    Symbol = "K",
                    Name = "Калий",
                    AtomicMass = 39.098,
                    Group = "1",
                    Period = "4",
                    Category = "Щелочные металлы",
                    ElectronConfiguration = "[Ar] 4s¹",
                    Electronegativity = 0.82,
                    MeltingPoint = 63.5,
                    BoilingPoint = 759,
                    DiscoveryYear = "1807",
                    Discoverer = "Хэмфри Дэви"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 20,
                    Symbol = "Ca",
                    Name = "Кальций",
                    AtomicMass = 40.078,
                    Group = "2",
                    Period = "4",
                    Category = "Щелочноземельные металлы",
                    ElectronConfiguration = "[Ar] 4s²",
                    Electronegativity = 1.00,
                    MeltingPoint = 842,
                    BoilingPoint = 1484,
                    DiscoveryYear = "1808",
                    Discoverer = "Хэмфри Дэви"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 21,
                    Symbol = "Sc",
                    Name = "Скандий",
                    AtomicMass = 44.956,
                    Group = "3",
                    Period = "4",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Ar] 3d¹ 4s²",
                    Electronegativity = 1.36,
                    MeltingPoint = 1541,
                    BoilingPoint = 2836,
                    DiscoveryYear = "1879",
                    Discoverer = "Ларс Фредерик Нильсон"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 22,
                    Symbol = "Ti",
                    Name = "Титан",
                    AtomicMass = 47.867,
                    Group = "4",
                    Period = "4",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Ar] 3d² 4s²",
                    Electronegativity = 1.54,
                    MeltingPoint = 1668,
                    BoilingPoint = 3287,
                    DiscoveryYear = "1791",
                    Discoverer = "Уильям Грегор"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 23,
                    Symbol = "V",
                    Name = "Ванадий",
                    AtomicMass = 50.942,
                    Group = "5",
                    Period = "4",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Ar] 3d³ 4s²",
                    Electronegativity = 1.63,
                    MeltingPoint = 1910,
                    BoilingPoint = 3407,
                    DiscoveryYear = "1801",
                    Discoverer = "Андрес Мануэль дель Рио"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 24,
                    Symbol = "Cr",
                    Name = "Хром",
                    AtomicMass = 51.996,
                    Group = "6",
                    Period = "4",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Ar] 3d⁵ 4s¹",
                    Electronegativity = 1.66,
                    MeltingPoint = 1907,
                    BoilingPoint = 2671,
                    DiscoveryYear = "1797",
                    Discoverer = "Луи Никола Воклен"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 25,
                    Symbol = "Mn",
                    Name = "Марганец",
                    AtomicMass = 54.938,
                    Group = "7",
                    Period = "4",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Ar] 3d⁵ 4s²",
                    Electronegativity = 1.55,
                    MeltingPoint = 1246,
                    BoilingPoint = 2061,
                    DiscoveryYear = "1774",
                    Discoverer = "Иоганн Готлиб Ган"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 26,
                    Symbol = "Fe",
                    Name = "Железо",
                    AtomicMass = 55.845,
                    Group = "8",
                    Period = "4",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Ar] 3d⁶ 4s²",
                    Electronegativity = 1.83,
                    MeltingPoint = 1538,
                    BoilingPoint = 2862,
                    DiscoveryYear = "Древность",
                    Discoverer = "Известно с древности"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 27,
                    Symbol = "Co",
                    Name = "Кобальт",
                    AtomicMass = 58.933,
                    Group = "9",
                    Period = "4",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Ar] 3d⁷ 4s²",
                    Electronegativity = 1.88,
                    MeltingPoint = 1495,
                    BoilingPoint = 2927,
                    DiscoveryYear = "1735",
                    Discoverer = "Георг Брандт"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 28,
                    Symbol = "Ni",
                    Name = "Никель",
                    AtomicMass = 58.693,
                    Group = "10",
                    Period = "4",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Ar] 3d⁸ 4s²",
                    Electronegativity = 1.91,
                    MeltingPoint = 1455,
                    BoilingPoint = 2913,
                    DiscoveryYear = "1751",
                    Discoverer = "Аксель Фредрик Кронштедт"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 29,
                    Symbol = "Cu",
                    Name = "Медь",
                    AtomicMass = 63.546,
                    Group = "11",
                    Period = "4",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Ar] 3d¹⁰ 4s¹",
                    Electronegativity = 1.90,
                    MeltingPoint = 1084.6,
                    BoilingPoint = 2562,
                    DiscoveryYear = "Древность",
                    Discoverer = "Известна с древности"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 30,
                    Symbol = "Zn",
                    Name = "Цинк",
                    AtomicMass = 65.38,
                    Group = "12",
                    Period = "4",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Ar] 3d¹⁰ 4s²",
                    Electronegativity = 1.65,
                    MeltingPoint = 419.5,
                    BoilingPoint = 907,
                    DiscoveryYear = "1746",
                    Discoverer = "Андреас Сигизмунд Маргграф"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 31,
                    Symbol = "Ga",
                    Name = "Галлий",
                    AtomicMass = 69.723,
                    Group = "13",
                    Period = "4",
                    Category = "Постпереходные металлы",
                    ElectronConfiguration = "[Ar] 3d¹⁰ 4s² 4p¹",
                    Electronegativity = 1.81,
                    MeltingPoint = 29.76,
                    BoilingPoint = 2204,
                    DiscoveryYear = "1875",
                    Discoverer = "Поль Эмиль Лекок де Буабодран"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 32,
                    Symbol = "Ge",
                    Name = "Германий",
                    AtomicMass = 72.630,
                    Group = "14",
                    Period = "4",
                    Category = "Металлоиды",
                    ElectronConfiguration = "[Ar] 3d¹⁰ 4s² 4p²",
                    Electronegativity = 2.01,
                    MeltingPoint = 938.3,
                    BoilingPoint = 2833,
                    DiscoveryYear = "1886",
                    Discoverer = "Клеменс Винклер"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 33,
                    Symbol = "As",
                    Name = "Мышьяк",
                    AtomicMass = 74.922,
                    Group = "15",
                    Period = "4",
                    Category = "Металлоиды",
                    ElectronConfiguration = "[Ar] 3d¹⁰ 4s² 4p³",
                    Electronegativity = 2.18,
                    MeltingPoint = 817,
                    BoilingPoint = 613,
                    DiscoveryYear = "Древность",
                    Discoverer = "Известен с древности"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 34,
                    Symbol = "Se",
                    Name = "Селен",
                    AtomicMass = 78.971,
                    Group = "16",
                    Period = "4",
                    Category = "Неметаллы",
                    ElectronConfiguration = "[Ar] 3d¹⁰ 4s² 4p⁴",
                    Electronegativity = 2.55,
                    MeltingPoint = 221,
                    BoilingPoint = 685,
                    DiscoveryYear = "1817",
                    Discoverer = "Йёнс Якоб Берцелиус"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 35,
                    Symbol = "Br",
                    Name = "Бром",
                    AtomicMass = 79.904,
                    Group = "17",
                    Period = "4",
                    Category = "Галогены",
                    ElectronConfiguration = "[Ar] 3d¹⁰ 4s² 4p⁵",
                    Electronegativity = 2.96,
                    MeltingPoint = -7.2,
                    BoilingPoint = 58.8,
                    DiscoveryYear = "1826",
                    Discoverer = "Антуан Жером Балар"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 36,
                    Symbol = "Kr",
                    Name = "Криптон",
                    AtomicMass = 83.798,
                    Group = "18",
                    Period = "4",
                    Category = "Благородные газы",
                    ElectronConfiguration = "[Ar] 3d¹⁰ 4s² 4p⁶",
                    MeltingPoint = -157.4,
                    BoilingPoint = -153.4,
                    DiscoveryYear = "1898",
                    Discoverer = "Уильям Рамзай, Моррис Траверс"
                });

                // 5 период
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 37,
                    Symbol = "Rb",
                    Name = "Рубидий",
                    AtomicMass = 85.468,
                    Group = "1",
                    Period = "5",
                    Category = "Щелочные металлы",
                    ElectronConfiguration = "[Kr] 5s¹",
                    Electronegativity = 0.82,
                    MeltingPoint = 39.3,
                    BoilingPoint = 688,
                    DiscoveryYear = "1861",
                    Discoverer = "Роберт Вильгельм Бунзен, Густав Роберт Кирхгоф"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 38,
                    Symbol = "Sr",
                    Name = "Стронций",
                    AtomicMass = 87.62,
                    Group = "2",
                    Period = "5",
                    Category = "Щелочноземельные металлы",
                    ElectronConfiguration = "[Kr] 5s²",
                    Electronegativity = 0.95,
                    MeltingPoint = 777,
                    BoilingPoint = 1382,
                    DiscoveryYear = "1790",
                    Discoverer = "Адер Кроуфорд"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 39,
                    Symbol = "Y",
                    Name = "Иттрий",
                    AtomicMass = 88.906,
                    Group = "3",
                    Period = "5",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Kr] 4d¹ 5s²",
                    Electronegativity = 1.22,
                    MeltingPoint = 1526,
                    BoilingPoint = 3345,
                    DiscoveryYear = "1794",
                    Discoverer = "Юхан Гадолин"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 40,
                    Symbol = "Zr",
                    Name = "Цирконий",
                    AtomicMass = 91.224,
                    Group = "4",
                    Period = "5",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Kr] 4d² 5s²",
                    Electronegativity = 1.33,
                    MeltingPoint = 1855,
                    BoilingPoint = 4409,
                    DiscoveryYear = "1789",
                    Discoverer = "Мартин Генрих Клапрот"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 41,
                    Symbol = "Nb",
                    Name = "Ниобий",
                    AtomicMass = 92.906,
                    Group = "5",
                    Period = "5",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Kr] 4d⁴ 5s¹",
                    Electronegativity = 1.6,
                    MeltingPoint = 2477,
                    BoilingPoint = 4744,
                    DiscoveryYear = "1801",
                    Discoverer = "Чарльз Хэтчетт"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 42,
                    Symbol = "Mo",
                    Name = "Молибден",
                    AtomicMass = 95.95,
                    Group = "6",
                    Period = "5",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Kr] 4d⁵ 5s¹",
                    Electronegativity = 2.16,
                    MeltingPoint = 2623,
                    BoilingPoint = 4639,
                    DiscoveryYear = "1778",
                    Discoverer = "Карл Вильгельм Шееле"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 43,
                    Symbol = "Tc",
                    Name = "Технеций",
                    AtomicMass = 98,
                    Group = "7",
                    Period = "5",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Kr] 4d⁵ 5s²",
                    Electronegativity = 1.9,
                    MeltingPoint = 2157,
                    BoilingPoint = 4265,
                    DiscoveryYear = "1937",
                    Discoverer = "Карло Перрье, Эмилио Сегре"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 44,
                    Symbol = "Ru",
                    Name = "Рутений",
                    AtomicMass = 101.07,
                    Group = "8",
                    Period = "5",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Kr] 4d⁷ 5s¹",
                    Electronegativity = 2.2,
                    MeltingPoint = 2334,
                    BoilingPoint = 4150,
                    DiscoveryYear = "1844",
                    Discoverer = "Карл Эрнст Клаус"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 45,
                    Symbol = "Rh",
                    Name = "Родий",
                    AtomicMass = 102.91,
                    Group = "9",
                    Period = "5",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Kr] 4d⁸ 5s¹",
                    Electronegativity = 2.28,
                    MeltingPoint = 1964,
                    BoilingPoint = 3695,
                    DiscoveryYear = "1803",
                    Discoverer = "Уильям Хайд Волластон"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 46,
                    Symbol = "Pd",
                    Name = "Палладий",
                    AtomicMass = 106.42,
                    Group = "10",
                    Period = "5",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Kr] 4d¹⁰",
                    Electronegativity = 2.20,
                    MeltingPoint = 1554.9,
                    BoilingPoint = 2963,
                    DiscoveryYear = "1803",
                    Discoverer = "Уильям Хайд Волластон"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 47,
                    Symbol = "Ag",
                    Name = "Серебро",
                    AtomicMass = 107.87,
                    Group = "11",
                    Period = "5",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Kr] 4d¹⁰ 5s¹",
                    Electronegativity = 1.93,
                    MeltingPoint = 961.8,
                    BoilingPoint = 2162,
                    DiscoveryYear = "Древность",
                    Discoverer = "Известно с древности"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 48,
                    Symbol = "Cd",
                    Name = "Кадмий",
                    AtomicMass = 112.41,
                    Group = "12",
                    Period = "5",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Kr] 4d¹⁰ 5s²",
                    Electronegativity = 1.69,
                    MeltingPoint = 321.1,
                    BoilingPoint = 767,
                    DiscoveryYear = "1817",
                    Discoverer = "Фридрих Штромейер"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 49,
                    Symbol = "In",
                    Name = "Индий",
                    AtomicMass = 114.82,
                    Group = "13",
                    Period = "5",
                    Category = "Постпереходные металлы",
                    ElectronConfiguration = "[Kr] 4d¹⁰ 5s² 5p¹",
                    Electronegativity = 1.78,
                    MeltingPoint = 156.6,
                    BoilingPoint = 2072,
                    DiscoveryYear = "1863",
                    Discoverer = "Фердинанд Райх, Иероним Теодор Рихтер"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 50,
                    Symbol = "Sn",
                    Name = "Олово",
                    AtomicMass = 118.71,
                    Group = "14",
                    Period = "5",
                    Category = "Постпереходные металлы",
                    ElectronConfiguration = "[Kr] 4d¹⁰ 5s² 5p²",
                    Electronegativity = 1.96,
                    MeltingPoint = 231.9,
                    BoilingPoint = 2602,
                    DiscoveryYear = "Древность",
                    Discoverer = "Известно с древности"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 51,
                    Symbol = "Sb",
                    Name = "Сурьма",
                    AtomicMass = 121.76,
                    Group = "15",
                    Period = "5",
                    Category = "Металлоиды",
                    ElectronConfiguration = "[Kr] 4d¹⁰ 5s² 5p³",
                    Electronegativity = 2.05,
                    MeltingPoint = 630.6,
                    BoilingPoint = 1587,
                    DiscoveryYear = "Древность",
                    Discoverer = "Известна с древности"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 52,
                    Symbol = "Te",
                    Name = "Теллур",
                    AtomicMass = 127.60,
                    Group = "16",
                    Period = "5",
                    Category = "Металлоиды",
                    ElectronConfiguration = "[Kr] 4d¹⁰ 5s² 5p⁴",
                    Electronegativity = 2.1,
                    MeltingPoint = 449.5,
                    BoilingPoint = 988,
                    DiscoveryYear = "1782",
                    Discoverer = "Франц-Йозеф Мюллер фон Райхенштейн"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 53,
                    Symbol = "I",
                    Name = "Иод",
                    AtomicMass = 126.90,
                    Group = "17",
                    Period = "5",
                    Category = "Галогены",
                    ElectronConfiguration = "[Kr] 4d¹⁰ 5s² 5p⁵",
                    Electronegativity = 2.66,
                    MeltingPoint = 113.7,
                    BoilingPoint = 184.3,
                    DiscoveryYear = "1811",
                    Discoverer = "Бернар Куртуа"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 54,
                    Symbol = "Xe",
                    Name = "Ксенон",
                    AtomicMass = 131.29,
                    Group = "18",
                    Period = "5",
                    Category = "Благородные газы",
                    ElectronConfiguration = "[Kr] 4d¹⁰ 5s² 5p⁶",
                    MeltingPoint = -111.8,
                    BoilingPoint = -108.1,
                    DiscoveryYear = "1898",
                    Discoverer = "Уильям Рамзай, Моррис Траверс"
                });

                // 6 период
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 55,
                    Symbol = "Cs",
                    Name = "Цезий",
                    AtomicMass = 132.91,
                    Group = "1",
                    Period = "6",
                    Category = "Щелочные металлы",
                    ElectronConfiguration = "[Xe] 6s¹",
                    Electronegativity = 0.79,
                    MeltingPoint = 28.4,
                    BoilingPoint = 671,
                    DiscoveryYear = "1860",
                    Discoverer = "Роберт Вильгельм Бунзен, Густав Роберт Кирхгоф"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 56,
                    Symbol = "Ba",
                    Name = "Барий",
                    AtomicMass = 137.33,
                    Group = "2",
                    Period = "6",
                    Category = "Щелочноземельные металлы",
                    ElectronConfiguration = "[Xe] 6s²",
                    Electronegativity = 0.89,
                    MeltingPoint = 727,
                    BoilingPoint = 1897,
                    DiscoveryYear = "1808",
                    Discoverer = "Хэмфри Дэви"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 57,
                    Symbol = "La",
                    Name = "Лантан",
                    AtomicMass = 138.91,
                    Group = "3",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 5d¹ 6s²",
                    Electronegativity = 1.1,
                    MeltingPoint = 920,
                    BoilingPoint = 3464,
                    DiscoveryYear = "1839",
                    Discoverer = "Карл Густав Мосандер"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 58,
                    Symbol = "Ce",
                    Name = "Церий",
                    AtomicMass = 140.12,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f¹ 5d¹ 6s²",
                    Electronegativity = 1.12,
                    MeltingPoint = 795,
                    BoilingPoint = 3443,
                    DiscoveryYear = "1803",
                    Discoverer = "Мартин Генрих Клапрот, Йёнс Якоб Берцелиус"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 59,
                    Symbol = "Pr",
                    Name = "Празеодим",
                    AtomicMass = 140.91,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f³ 6s²",
                    Electronegativity = 1.13,
                    MeltingPoint = 935,
                    BoilingPoint = 3520,
                    DiscoveryYear = "1885",
                    Discoverer = "Карл Ауэр фон Вельсбах"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 60,
                    Symbol = "Nd",
                    Name = "Неодим",
                    AtomicMass = 144.24,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f⁴ 6s²",
                    Electronegativity = 1.14,
                    MeltingPoint = 1024,
                    BoilingPoint = 3074,
                    DiscoveryYear = "1885",
                    Discoverer = "Карл Ауэр фон Вельсбах"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 61,
                    Symbol = "Pm",
                    Name = "Прометий",
                    AtomicMass = 145,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f⁵ 6s²",
                    Electronegativity = 1.13,
                    MeltingPoint = 1042,
                    BoilingPoint = 3000,
                    DiscoveryYear = "1945",
                    Discoverer = "Джейкоб А. Маринский, Лоуренс Е. Гленденин"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 62,
                    Symbol = "Sm",
                    Name = "Самарий",
                    AtomicMass = 150.36,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f⁶ 6s²",
                    Electronegativity = 1.17,
                    MeltingPoint = 1072,
                    BoilingPoint = 1900,
                    DiscoveryYear = "1879",
                    Discoverer = "Лекок де Буабодран"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 63,
                    Symbol = "Eu",
                    Name = "Европий",
                    AtomicMass = 151.96,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f⁷ 6s²",
                    Electronegativity = 1.2,
                    MeltingPoint = 822,
                    BoilingPoint = 1529,
                    DiscoveryYear = "1901",
                    Discoverer = "Эжен-Анатоль Демарсе"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 64,
                    Symbol = "Gd",
                    Name = "Гадолиний",
                    AtomicMass = 157.25,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f⁷ 5d¹ 6s²",
                    Electronegativity = 1.2,
                    MeltingPoint = 1312,
                    BoilingPoint = 3273,
                    DiscoveryYear = "1880",
                    Discoverer = "Жан Шарль Галиссар де Мариньяк"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 65,
                    Symbol = "Tb",
                    Name = "Тербий",
                    AtomicMass = 158.93,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f⁹ 6s²",
                    Electronegativity = 1.2,
                    MeltingPoint = 1356,
                    BoilingPoint = 3230,
                    DiscoveryYear = "1843",
                    Discoverer = "Карл Густав Мосандер"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 66,
                    Symbol = "Dy",
                    Name = "Диспрозий",
                    AtomicMass = 162.50,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f¹⁰ 6s²",
                    Electronegativity = 1.22,
                    MeltingPoint = 1407,
                    BoilingPoint = 2567,
                    DiscoveryYear = "1886",
                    Discoverer = "Лекок де Буабодран"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 67,
                    Symbol = "Ho",
                    Name = "Гольмий",
                    AtomicMass = 164.93,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f¹¹ 6s²",
                    Electronegativity = 1.23,
                    MeltingPoint = 1461,
                    BoilingPoint = 2720,
                    DiscoveryYear = "1878",
                    Discoverer = "Марк Делафонтен, Жак-Луи Соре"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 68,
                    Symbol = "Er",
                    Name = "Эрбий",
                    AtomicMass = 167.26,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f¹² 6s²",
                    Electronegativity = 1.24,
                    MeltingPoint = 1529,
                    BoilingPoint = 2868,
                    DiscoveryYear = "1843",
                    Discoverer = "Карл Густав Мосандер"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 69,
                    Symbol = "Tm",
                    Name = "Тулий",
                    AtomicMass = 168.93,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f¹³ 6s²",
                    Electronegativity = 1.25,
                    MeltingPoint = 1545,
                    BoilingPoint = 1950,
                    DiscoveryYear = "1879",
                    Discoverer = "Пер Теодор Клеве"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 70,
                    Symbol = "Yb",
                    Name = "Иттербий",
                    AtomicMass = 173.05,
                    Group = "n/a",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 6s²",
                    Electronegativity = 1.1,
                    MeltingPoint = 819,
                    BoilingPoint = 1196,
                    DiscoveryYear = "1878",
                    Discoverer = "Жан Шарль Галиссар де Мариньяк"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 71,
                    Symbol = "Lu",
                    Name = "Лютеций",
                    AtomicMass = 174.97,
                    Group = "3",
                    Period = "6",
                    Category = "Лантаноиды",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d¹ 6s²",
                    Electronegativity = 1.27,
                    MeltingPoint = 1663,
                    BoilingPoint = 3402,
                    DiscoveryYear = "1907",
                    Discoverer = "Жорж Урбен, Карл Ауэр фон Вельсбах"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 72,
                    Symbol = "Hf",
                    Name = "Гафний",
                    AtomicMass = 178.49,
                    Group = "4",
                    Period = "6",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d² 6s²",
                    Electronegativity = 1.3,
                    MeltingPoint = 2233,
                    BoilingPoint = 4603,
                    DiscoveryYear = "1923",
                    Discoverer = "Дирк Костер, Дьёрдь де Хевеши"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 73,
                    Symbol = "Ta",
                    Name = "Тантал",
                    AtomicMass = 180.95,
                    Group = "5",
                    Period = "6",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d³ 6s²",
                    Electronegativity = 1.5,
                    MeltingPoint = 3017,
                    BoilingPoint = 5458,
                    DiscoveryYear = "1802",
                    Discoverer = "Андерс Густав Экеберг"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 74,
                    Symbol = "W",
                    Name = "Вольфрам",
                    AtomicMass = 183.84,
                    Group = "6",
                    Period = "6",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d⁴ 6s²",
                    Electronegativity = 2.36,
                    MeltingPoint = 3422,
                    BoilingPoint = 5555,
                    DiscoveryYear = "1783",
                    Discoverer = "Хуан Хосе Эльхуяр, Фаусто Эльхуяр"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 75,
                    Symbol = "Re",
                    Name = "Рений",
                    AtomicMass = 186.21,
                    Group = "7",
                    Period = "6",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d⁵ 6s²",
                    Electronegativity = 1.9,
                    MeltingPoint = 3186,
                    BoilingPoint = 5596,
                    DiscoveryYear = "1925",
                    Discoverer = "Вальтер Ноддак, Ида Ноддак"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 76,
                    Symbol = "Os",
                    Name = "Осмий",
                    AtomicMass = 190.23,
                    Group = "8",
                    Period = "6",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d⁶ 6s²",
                    Electronegativity = 2.2,
                    MeltingPoint = 3033,
                    BoilingPoint = 5012,
                    DiscoveryYear = "1803",
                    Discoverer = "Смитсон Теннант"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 77,
                    Symbol = "Ir",
                    Name = "Иридий",
                    AtomicMass = 192.22,
                    Group = "9",
                    Period = "6",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d⁷ 6s²",
                    Electronegativity = 2.20,
                    MeltingPoint = 2446,
                    BoilingPoint = 4428,
                    DiscoveryYear = "1803",
                    Discoverer = "Смитсон Теннант"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 78,
                    Symbol = "Pt",
                    Name = "Платина",
                    AtomicMass = 195.08,
                    Group = "10",
                    Period = "6",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d⁹ 6s¹",
                    Electronegativity = 2.28,
                    MeltingPoint = 1768.3,
                    BoilingPoint = 3825,
                    DiscoveryYear = "1735",
                    Discoverer = "Антонио де Ульоа"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 79,
                    Symbol = "Au",
                    Name = "Золото",
                    AtomicMass = 196.97,
                    Group = "11",
                    Period = "6",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d¹⁰ 6s¹",
                    Electronegativity = 2.54,
                    MeltingPoint = 1064.2,
                    BoilingPoint = 2856,
                    DiscoveryYear = "Древность",
                    Discoverer = "Известно с древности"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 80,
                    Symbol = "Hg",
                    Name = "Ртуть",
                    AtomicMass = 200.59,
                    Group = "12",
                    Period = "6",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d¹⁰ 6s²",
                    Electronegativity = 2.00,
                    MeltingPoint = -38.83,
                    BoilingPoint = 356.73,
                    DiscoveryYear = "Древность",
                    Discoverer = "Известна с древности"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 81,
                    Symbol = "Tl",
                    Name = "Таллий",
                    AtomicMass = 204.38,
                    Group = "13",
                    Period = "6",
                    Category = "Постпереходные металлы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d¹⁰ 6s² 6p¹",
                    Electronegativity = 1.62,
                    MeltingPoint = 304,
                    BoilingPoint = 1473,
                    DiscoveryYear = "1861",
                    Discoverer = "Уильям Крукс"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 82,
                    Symbol = "Pb",
                    Name = "Свинец",
                    AtomicMass = 207.2,
                    Group = "14",
                    Period = "6",
                    Category = "Постпереходные металлы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d¹⁰ 6s² 6p²",
                    Electronegativity = 2.33,
                    MeltingPoint = 327.5,
                    BoilingPoint = 1749,
                    DiscoveryYear = "Древность",
                    Discoverer = "Известен с древности"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 83,
                    Symbol = "Bi",
                    Name = "Висмут",
                    AtomicMass = 208.98,
                    Group = "15",
                    Period = "6",
                    Category = "Постпереходные металлы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d¹⁰ 6s² 6p³",
                    Electronegativity = 2.02,
                    MeltingPoint = 271.4,
                    BoilingPoint = 1564,
                    DiscoveryYear = "Древность",
                    Discoverer = "Клод Жоффруа Младший"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 84,
                    Symbol = "Po",
                    Name = "Полоний",
                    AtomicMass = 209,
                    Group = "16",
                    Period = "6",
                    Category = "Металлоиды",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d¹⁰ 6s² 6p⁴",
                    Electronegativity = 2.0,
                    MeltingPoint = 254,
                    BoilingPoint = 962,
                    DiscoveryYear = "1898",
                    Discoverer = "Пьер Кюри, Мария Кюри"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 85,
                    Symbol = "At",
                    Name = "Астат",
                    AtomicMass = 210,
                    Group = "17",
                    Period = "6",
                    Category = "Галогены",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d¹⁰ 6s² 6p⁵",
                    Electronegativity = 2.2,
                    MeltingPoint = 302,
                    BoilingPoint = 337,
                    DiscoveryYear = "1940",
                    Discoverer = "Дейл Р. Корсон, Кеннет Росс Маккензи, Эмилио Сегре"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 86,
                    Symbol = "Rn",
                    Name = "Радон",
                    AtomicMass = 222,
                    Group = "18",
                    Period = "6",
                    Category = "Благородные газы",
                    ElectronConfiguration = "[Xe] 4f¹⁴ 5d¹⁰ 6s² 6p⁶",
                    MeltingPoint = -71,
                    BoilingPoint = -61.7,
                    DiscoveryYear = "1900",
                    Discoverer = "Фридрих Эрнст Дорн"
                });

                // 7 период
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 87,
                    Symbol = "Fr",
                    Name = "Франций",
                    AtomicMass = 223,
                    Group = "1",
                    Period = "7",
                    Category = "Щелочные металлы",
                    ElectronConfiguration = "[Rn] 7s¹",
                    Electronegativity = 0.7,
                    MeltingPoint = 27,
                    BoilingPoint = 677,
                    DiscoveryYear = "1939",
                    Discoverer = "Маргарита Перей"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 88,
                    Symbol = "Ra",
                    Name = "Радий",
                    AtomicMass = 226,
                    Group = "2",
                    Period = "7",
                    Category = "Щелочноземельные металлы",
                    ElectronConfiguration = "[Rn] 7s²",
                    Electronegativity = 0.9,
                    MeltingPoint = 700,
                    BoilingPoint = 1737,
                    DiscoveryYear = "1898",
                    Discoverer = "Пьер Кюри, Мария Кюри"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 89,
                    Symbol = "Ac",
                    Name = "Актиний",
                    AtomicMass = 227,
                    Group = "3",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 6d¹ 7s²",
                    Electronegativity = 1.1,
                    MeltingPoint = 1050,
                    BoilingPoint = 3200,
                    DiscoveryYear = "1899",
                    Discoverer = "Андре-Луи Дебьерн"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 90,
                    Symbol = "Th",
                    Name = "Торий",
                    AtomicMass = 232.04,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 6d² 7s²",
                    Electronegativity = 1.3,
                    MeltingPoint = 1750,
                    BoilingPoint = 4788,
                    DiscoveryYear = "1828",
                    Discoverer = "Йёнс Якоб Берцелиус"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 91,
                    Symbol = "Pa",
                    Name = "Протактиний",
                    AtomicMass = 231.04,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f² 6d¹ 7s²",
                    Electronegativity = 1.5,
                    MeltingPoint = 1572,
                    BoilingPoint = 4000,
                    DiscoveryYear = "1913",
                    Discoverer = "Казимеж Фаянс, Освальд Хельмут Геринг"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 92,
                    Symbol = "U",
                    Name = "Уран",
                    AtomicMass = 238.03,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f³ 6d¹ 7s²",
                    Electronegativity = 1.38,
                    MeltingPoint = 1135,
                    BoilingPoint = 4131,
                    DiscoveryYear = "1789",
                    Discoverer = "Мартин Генрих Клапрот"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 93,
                    Symbol = "Np",
                    Name = "Нептуний",
                    AtomicMass = 237,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f⁴ 6d¹ 7s²",
                    Electronegativity = 1.36,
                    MeltingPoint = 644,
                    BoilingPoint = 4174,
                    DiscoveryYear = "1940",
                    Discoverer = "Эдвин Макмиллан, Филип Х. Абельсон"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 94,
                    Symbol = "Pu",
                    Name = "Плутоний",
                    AtomicMass = 244,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f⁶ 7s²",
                    Electronegativity = 1.28,
                    MeltingPoint = 640,
                    BoilingPoint = 3228,
                    DiscoveryYear = "1940",
                    Discoverer = "Гленн Т. Сиборг, Джозеф В. Кеннеди, Эдвард М. Макмиллан"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 95,
                    Symbol = "Am",
                    Name = "Америций",
                    AtomicMass = 243,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f⁷ 7s²",
                    Electronegativity = 1.3,
                    MeltingPoint = 1176,
                    BoilingPoint = 2011,
                    DiscoveryYear = "1944",
                    Discoverer = "Гленн Т. Сиборг, Ральф А. Джеймс, Леон О. Морган, Альберт Гиорсо"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 96,
                    Symbol = "Cm",
                    Name = "Кюрий",
                    AtomicMass = 247,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f⁷ 6d¹ 7s²",
                    Electronegativity = 1.3,
                    MeltingPoint = 1345,
                    BoilingPoint = 3110,
                    DiscoveryYear = "1944",
                    Discoverer = "Гленн Т. Сиборг, Ральф А. Джеймс, Альберт Гиорсо"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 97,
                    Symbol = "Bk",
                    Name = "Берклий",
                    AtomicMass = 247,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f⁹ 7s²",
                    Electronegativity = 1.3,
                    MeltingPoint = 986,
                    BoilingPoint = 2627,
                    DiscoveryYear = "1949",
                    Discoverer = "Гленн Т. Сиборг, Альберт Гиорсо, Стэнли Дж. Томпсон, Кеннет Стрит"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 98,
                    Symbol = "Cf",
                    Name = "Калифорний",
                    AtomicMass = 251,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f¹⁰ 7s²",
                    Electronegativity = 1.3,
                    MeltingPoint = 900,
                    BoilingPoint = 1470,
                    DiscoveryYear = "1950",
                    Discoverer = "Гленн Т. Сиборг, Альберт Гиорсо, Кеннет Стрит, Стэнли Дж. Томпсон"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 99,
                    Symbol = "Es",
                    Name = "Эйнштейний",
                    AtomicMass = 252,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f¹¹ 7s²",
                    Electronegativity = 1.3,
                    MeltingPoint = 860,
                    BoilingPoint = 996,
                    DiscoveryYear = "1952",
                    Discoverer = "Альберт Гиорсо и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 100,
                    Symbol = "Fm",
                    Name = "Фермий",
                    AtomicMass = 257,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f¹² 7s²",
                    Electronegativity = 1.3,
                    MeltingPoint = 1527,
                    BoilingPoint = 1127,
                    DiscoveryYear = "1952",
                    Discoverer = "Альберт Гиорсо и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 101,
                    Symbol = "Md",
                    Name = "Менделевий",
                    AtomicMass = 258,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f¹³ 7s²",
                    Electronegativity = 1.3,
                    MeltingPoint = 827,
                    BoilingPoint = 1127,
                    DiscoveryYear = "1955",
                    Discoverer = "Альберт Гиорсо, Гленн Т. Сиборг и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 102,
                    Symbol = "No",
                    Name = "Нобелий",
                    AtomicMass = 259,
                    Group = "n/a",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 7s²",
                    Electronegativity = 1.3,
                    MeltingPoint = 827,
                    BoilingPoint = 1127,
                    DiscoveryYear = "1958",
                    Discoverer = "Альберт Гиорсо, Гленн Т. Сиборг и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 103,
                    Symbol = "Lr",
                    Name = "Лоуренсий",
                    AtomicMass = 262,
                    Group = "3",
                    Period = "7",
                    Category = "Актиноиды",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 7s² 7p¹",
                    Electronegativity = 1.3,
                    MeltingPoint = 1627,
                    BoilingPoint = 1127,
                    DiscoveryYear = "1961",
                    Discoverer = "Альберт Гиорсо и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 104,
                    Symbol = "Rf",
                    Name = "Резерфордий",
                    AtomicMass = 267,
                    Group = "4",
                    Period = "7",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d² 7s²",
                    DiscoveryYear = "1964",
                    Discoverer = "Георгий Флёров и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 105,
                    Symbol = "Db",
                    Name = "Дубний",
                    AtomicMass = 268,
                    Group = "5",
                    Period = "7",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d³ 7s²",
                    DiscoveryYear = "1967",
                    Discoverer = "Георгий Флёров и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 106,
                    Symbol = "Sg",
                    Name = "Сиборгий",
                    AtomicMass = 269,
                    Group = "6",
                    Period = "7",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d⁴ 7s²",
                    DiscoveryYear = "1974",
                    Discoverer = "Альберт Гиорсо и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 107,
                    Symbol = "Bh",
                    Name = "Борий",
                    AtomicMass = 270,
                    Group = "7",
                    Period = "7",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d⁵ 7s²",
                    DiscoveryYear = "1981",
                    Discoverer = "Петер Армбрустер, Готтфрид Мюнценберг и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 108,
                    Symbol = "Hs",
                    Name = "Хассий",
                    AtomicMass = 269,
                    Group = "8",
                    Period = "7",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d⁶ 7s²",
                    DiscoveryYear = "1984",
                    Discoverer = "Петер Армбрустер, Готтфрид Мюнценберг и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 109,
                    Symbol = "Mt",
                    Name = "Мейтнерий",
                    AtomicMass = 278,
                    Group = "9",
                    Period = "7",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d⁷ 7s²",
                    DiscoveryYear = "1982",
                    Discoverer = "Петер Армбрустер, Готтфрид Мюнценберг и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 110,
                    Symbol = "Ds",
                    Name = "Дармштадтий",
                    AtomicMass = 281,
                    Group = "10",
                    Period = "7",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d⁸ 7s²",
                    DiscoveryYear = "1994",
                    Discoverer = "Зигурд Хофман и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 111,
                    Symbol = "Rg",
                    Name = "Рентгений",
                    AtomicMass = 282,
                    Group = "11",
                    Period = "7",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d⁹ 7s²",
                    DiscoveryYear = "1994",
                    Discoverer = "Зигурд Хофман и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 112,
                    Symbol = "Cn",
                    Name = "Коперниций",
                    AtomicMass = 285,
                    Group = "12",
                    Period = "7",
                    Category = "Переходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d¹⁰ 7s²",
                    DiscoveryYear = "1996",
                    Discoverer = "Зигурд Хофман и др."
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 113,
                    Symbol = "Nh",
                    Name = "Нихоний",
                    AtomicMass = 286,
                    Group = "13",
                    Period = "7",
                    Category = "Постпереходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d¹⁰ 7s² 7p¹",
                    DiscoveryYear = "2004",
                    Discoverer = "RIKEN (Япония)"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 114,
                    Symbol = "Fl",
                    Name = "Флеровий",
                    AtomicMass = 289,
                    Group = "14",
                    Period = "7",
                    Category = "Постпереходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d¹⁰ 7s² 7p²",
                    DiscoveryYear = "1999",
                    Discoverer = "ОИЯИ (Россия)"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 115,
                    Symbol = "Mc",
                    Name = "Московий",
                    AtomicMass = 290,
                    Group = "15",
                    Period = "7",
                    Category = "Постпереходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d¹⁰ 7s² 7p³",
                    DiscoveryYear = "2004",
                    Discoverer = "ОИЯИ (Россия)"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 116,
                    Symbol = "Lv",
                    Name = "Ливерморий",
                    AtomicMass = 293,
                    Group = "16",
                    Period = "7",
                    Category = "Постпереходные металлы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d¹⁰ 7s² 7p⁴",
                    DiscoveryYear = "2000",
                    Discoverer = "ОИЯИ (Россия)"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 117,
                    Symbol = "Ts",
                    Name = "Теннессин",
                    AtomicMass = 294,
                    Group = "17",
                    Period = "7",
                    Category = "Галогены",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d¹⁰ 7s² 7p⁵",
                    DiscoveryYear = "2010",
                    Discoverer = "ОИЯИ (Россия)"
                });
                allElements.Add(new ChemicalElement
                {
                    AtomicNumber = 118,
                    Symbol = "Og",
                    Name = "Оганесон",
                    AtomicMass = 294,
                    Group = "18",
                    Period = "7",
                    Category = "Благородные газы",
                    ElectronConfiguration = "[Rn] 5f¹⁴ 6d¹⁰ 7s² 7p⁶",
                    DiscoveryYear = "2006",
                    Discoverer = "ОИЯИ (Россия)"
                });

                ElementsListBox.ItemsSource = allElements;
                ElementsListBox.DisplayMemberPath = "DisplayName";

                ResultsCountText.Text = $"Всего элементов: {allElements.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                string searchText = SearchTextBox.Text.ToLower();
                string selectedCategory = (CategoryComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

                if (string.IsNullOrWhiteSpace(searchText) || searchText == "введите для поиска...")
                {
                    if (selectedCategory == "Все элементы")
                    {
                        ElementsListBox.ItemsSource = allElements;
                    }
                    else
                    {
                        var filtered = allElements.Where(el => el.Category == selectedCategory);
                        ElementsListBox.ItemsSource = filtered;
                    }
                }
                else
                {
                    var filtered = allElements.Where(element =>
                        element.Name.ToLower().Contains(searchText) ||
                        element.Symbol.ToLower().Contains(searchText) ||
                        element.AtomicNumber.ToString().Contains(searchText) ||
                        element.Category.ToLower().Contains(searchText));

                    ElementsListBox.ItemsSource = filtered;
                }

                // Обновляем счетчик
                var currentItems = ElementsListBox.ItemsSource as IEnumerable<ChemicalElement>;
                ResultsCountText.Text = $"Показано: {(currentItems?.Count() ?? 0)} из {allElements.Count}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка поиска: {ex.Message}");
            }
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SearchTextBox_TextChanged(null, null);
        }

        private void ElementsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (ElementsListBox.SelectedItem is ChemicalElement element)
                {
                    ElementTitle.Text = element.Name;
                    AtomicNumberText.Text = element.AtomicNumber.ToString();
                    SymbolText.Text = element.Symbol;
                    AtomicMassText.Text = element.AtomicMass.ToString("F3") + " а.е.м.";
                    GroupText.Text = element.Group;
                    PeriodText.Text = element.Period;
                    CategoryText.Text = element.Category;
                    ElectronConfigText.Text = element.ElectronConfiguration ?? "—";
                    ElectronegativityText.Text = element.Electronegativity?.ToString("F2") ?? "—";
                    DiscoveryYearText.Text = element.DiscoveryYear ?? "—";
                    DiscovererText.Text = element.Discoverer ?? "—";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка отображения: {ex.Message}");
            }
        }
    }
}