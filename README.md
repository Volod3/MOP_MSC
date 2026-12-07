# MOP (оптимізована збірка)

Оптимізований MOP для My Summer Car (MSCLoader). Працює і в одиночній грі, і з WreckMP.

Базується на MOP від Athlon007.

## Встановлення

1. `MOP.dll` -> `My Summer Car/Mods/`
2. Якщо є папка `Assets/MOP` -> `My Summer Car/Mods/Assets/`

## LOW-END PC MODE (для слабких ноутбуків)

Вмикається в MOP -> налаштування -> LOW-END PC MODE (за замовчуванням вимкнено).

- тіні повністю вимкнено (QualitySettings + усі світла), хмари вимкнено (за назвою "cloud"), текстури вдвічі менші, AA вимкнено, 0 піксельних світел
- дальність промальовування за слайдером (за замовч. 350 м) + туман на краю, обмеження FPS (слайдер, за замовч. 40), vSync вимкнено
- lodBias 0.3, нижчі LOD, анізотропна фільтрація вимкнена, soft vegetation вимкнено
- сліди від шин (skidmarks) вимкнено
- НЕ вимикає предмети/транспорт/фізику -> синхронізація WreckMP не чіпається
- вимкнення галочки повертає оригінальні налаштування графіки
- консоль: `mop lowend on` / `mop lowend off`

## Збірка з вихідників

Потрібні: .NET SDK (6+) і встановлена My Summer Car з MSCLoader.

```
cd src/MOP
dotnet build -c Release -p:GamePath="C:\Program Files (x86)\Steam\steamapps\common\My Summer Car"
```

Результат: `src/MOP/bin/Release/net35/MOP.dll`.

Ресурси (`mop.bundle`, `changelog.txt` тощо) лежать у `res/files`; `res/gen.cs` генерує
`MOP.Properties.Resources.resources` (вже готовий файл у `src/MOP/Resources`).

Папка `patches/` — патчі відносно оригінального коду (довідково).
