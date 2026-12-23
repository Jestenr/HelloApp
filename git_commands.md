# Команды практической работы

## Первичная настройка (подставьте свои данные)
```bash
git config --global user.name "Ваше Имя"
git config --global user.email "ваш-email@example.com"
git config --global core.autocrlf true
git config --global init.defaultBranch main
git config --list
git --version
```

## Если нужно повторить этапы с нуля
```bash
git init
git add .gitignore Program.cs HelloApp.csproj README.md
git commit -m "Начальная версия проекта HelloApp"
git switch -c feature-weather
# добавить/изменить вывод погоды
git add Program.cs
git commit -m "Добавлен вывод случайной погоды"
git switch main
git merge feature-weather
git branch -d feature-weather
git log --oneline --graph --all
```

## Учебный конфликт
В подготовленной истории конфликт уже разрешён и отражён в коммите.
Для демонстрации конфликтов можно создать две ветки от общего коммита, изменить
одну и ту же строку в Program.cs по-разному, выполнить слияние и вручную оставить
нужный вариант. После разрешения:
```bash
git add Program.cs
git commit -m "Разрешён конфликт слияния"
```
