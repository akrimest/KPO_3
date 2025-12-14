# 📁 Структура проекта - Детальное описание

## 📋 Оглавление

1. [Обзор проекта](#обзор-проекта)
2. [Цели проекта](#цели-проекта)
3. [Архитектурные блоки](#архитектурные-блоки)
4. [Детальное описание файлов](#детальное-описание-файлов)
5. [Взаимодействие компонентов](#взаимодействие-компонентов)

---

## 🎯 Обзор проекта

**Название:** Система антиплагиата (Plagiarism Detection System)

**Тип:** Микросервисное веб-приложение

**Язык:** C# (.NET 8.0)

**Архитектура:** Микросервисная с API Gateway

**Количество сервисов:** 3 микросервиса + API Gateway

**Базы данных:** SQLite (по одной на каждый сервис)

---

## 🎯 Цели проекта

### Основные цели

1. **Обнаружение плагиата** — автоматическое выявление заимствований в студенческих работах
2. **Микросервисная архитектура** — разделение функциональности на независимые сервисы
3. **Масштабируемость** — возможность горизонтального масштабирования
4. **Надежность** — обработка ошибок и retry-логика
5. **Документированность** — полная API документация через Swagger

### Функциональные требования

- ✅ Загрузка файлов студентов
- ✅ Автоматический анализ на плагиат
- ✅ Генерация отчетов
- ✅ Аналитика по заданиям
- ✅ Генерация облака слов
- ✅ REST API для всех операций

### Нефункциональные требования

- ✅ Контейнеризация через Docker
- ✅ Логирование всех операций
- ✅ Health checks для мониторинга
- ✅ Обработка ошибок и retry-логика
- ✅ Документация API через Swagger

---

## 🏗️ Архитектурные блоки

### Блок 1: API Gateway

**Назначение:** Единая точка входа, маршрутизация запросов

**Порт:** 5000

**Зависимости:** File Storing Service, File Analysis Service

**Основные функции:**
- Прием HTTP-запросов от клиентов
- Координация работы микросервисов
- Агрегация данных из нескольких сервисов
- Обработка ошибок

### Блок 2: File Storing Service

**Назначение:** Хранение файлов и управление подачами

**Порт:** 5001

**Зависимости:** Нет (базовый сервис)

**Основные функции:**
- Загрузка и сохранение файлов
- Управление метаданными файлов
- Создание и управление записями о подачах
- Вычисление хешей файлов

### Блок 3: File Analysis Service

**Назначение:** Анализ файлов на плагиат

**Порт:** 5002

**Зависимости:** File Storing Service

**Основные функции:**
- Анализ текста на плагиат
- Генерация отчетов
- Создание облака слов
- Хранение результатов анализа

---

## 📂 Детальное описание файлов

### 📁 Корневая директория

#### `docker-compose.yml`

**Назначение:** Оркестрация всех микросервисов через Docker Compose

**Содержимое:**
- Определение 3 сервисов (api-gateway, file-storing-service, file-analysis-service)
- Настройка портов (5000, 5001, 5002)
- Настройка Docker volumes для данных и логов
- Настройка сети `plagiarism-net`
- Health checks для каждого сервиса
- Зависимости между сервисами (`depends_on`)

**Ключевые настройки:**
- Порты: 5000 (Gateway), 5001 (Storing), 5002 (Analysis)
- Volumes: file-storage, file-data, analysis-data, logs
- Network: plagiarism-net (bridge)
- Health checks: curl на /health endpoint

**Как работает:**
1. При запуске `docker compose up` создаются все контейнеры
2. Сервисы запускаются в правильном порядке (с учетом `depends_on`)
3. Health checks проверяют готовность сервисов
4. Все сервисы подключаются к одной сети для взаимодействия

#### `.gitignore`

**Назначение:** Исключение файлов из системы контроля версий

**Игнорируемые файлы:**
- `bin/`, `obj/` — скомпилированные файлы
- `*.db` — базы данных SQLite
- `logs/` — файлы логов
- `uploads/` — загруженные файлы
- `.vs/`, `.vscode/` — настройки IDE

#### `README.md`

**Назначение:** Основная документация проекта

**Содержимое:**
- Описание системы
- Архитектура
- Инструкции по установке и запуску
- Руководство по использованию
- API документация
- Решение проблем

#### `PROJECT_STRUCTURE.md`

**Назначение:** Детальное описание структуры проекта (этот файл)

#### `PlagiarismSystem.postman_collection.json`

**Назначение:** Коллекция Postman для тестирования API

**Содержимое:**
- Предопределенные запросы для всех endpoints
- Примеры данных для тестирования
- Настройки окружения

---

### 📁 ApiGateway/

**Назначение:** API Gateway — единая точка входа в систему

#### `ApiGateway.csproj`

**Назначение:** Файл проекта .NET

**Зависимости:**
- `Microsoft.AspNetCore.App` — ASP.NET Core
- `Serilog.AspNetCore` — логирование
- `Polly.Extensions.Http` — retry-логика
- `Swashbuckle.AspNetCore` — Swagger

**Настройки:**
- Target Framework: net8.0
- Nullable: enabled

#### `Program.cs`

**Назначение:** Точка входа приложения, настройка сервисов

**Основные функции:**

1. **Настройка Serilog:**
   - Логирование в консоль
   - Логирование в файл (`logs/api-gateway-.txt`)
   - Rolling interval: день

2. **Настройка MVC и Swagger:**
   - Добавление контроллеров
   - Настройка Swagger UI
   - Документация API

3. **Настройка HTTP-клиентов:**
   - HttpClient для File Storing Service
   - HttpClient для File Analysis Service
   - Retry-политика через Polly (3 попытки)
   - Таймаут: 30 секунд

4. **Настройка CORS:**
   - Политика "AllowAll" (для разработки)

5. **Health check endpoint:**
   - GET `/health` — проверка работоспособности

6. **Редирект с корня:**
   - GET `/` → редирект на `/swagger`

**Как работает:**
- При запуске регистрируются все сервисы через Dependency Injection
- Настраиваются HTTP-клиенты с retry-логикой
- Запускается веб-сервер на порту 5000
- Swagger доступен по адресу `/swagger`

#### `appsettings.json`

**Назначение:** Конфигурация приложения

**Содержимое:**
- URL сервисов (File Storing Service, File Analysis Service)
- Настройки логирования
- Настройки Swagger

#### `Dockerfile`

**Назначение:** Инструкции для сборки Docker-образа

**Этапы сборки:**

1. **Base stage:**
   - Образ: `mcr.microsoft.com/dotnet/aspnet:8.0`
   - Рабочая директория: `/app`
   - Порт: 5000
   - Установка curl для health checks

2. **Build stage:**
   - Образ: `mcr.microsoft.com/dotnet/sdk:8.0`
   - Восстановление зависимостей
   - Копирование исходного кода
   - Сборка проекта

3. **Publish stage:**
   - Публикация проекта в Release режиме

4. **Final stage:**
   - Копирование опубликованных файлов
   - Точка входа: `dotnet ApiGateway.dll`

**Как работает:**
- Docker собирает многоэтапный образ
- Итоговый образ содержит только runtime, без SDK
- Размер образа оптимизирован

#### `Controllers/GatewayController.cs`

**Назначение:** Обработка HTTP-запросов от клиентов

**Endpoints:**

1. **POST `/api/gateway/submissions`**
   - Загрузка работы студента
   - Параметры: `studentName`, `assignmentId`, `file` (multipart/form-data)
   - Валидация: размер файла (макс. 50 MB), непустое имя
   - Возвращает: `SubmissionAnalysisDto`

2. **GET `/api/gateway/submissions/{submissionId}/report`**
   - Получение отчета по работе
   - Возвращает: `AnalysisReportDto`

3. **GET `/api/gateway/assignments/{assignmentId}/reports`**
   - Получение аналитики по заданию
   - Возвращает: `AssignmentAnalyticsDto`

4. **GET `/api/gateway/submissions/{submissionId}/wordcloud`**
   - Получение URL облака слов
   - Возвращает: `WordCloudDto`

**Обработка ошибок:**
- 400 Bad Request — ошибки валидации
- 404 Not Found — ресурс не найден
- 503 Service Unavailable — сервис недоступен
- 500 Internal Server Error — внутренняя ошибка

**Как работает:**
- Контроллер получает запросы от клиентов
- Вызывает методы `GatewayService` для обработки
- Возвращает результаты в формате JSON
- Логирует все операции и ошибки

#### `Services/IGatewayService.cs`

**Назначение:** Интерфейс сервиса координации

**Методы:**
- `SubmitWorkAsync` — обработка загрузки работы
- `GetSubmissionReportAsync` — получение отчета
- `GetAssignmentAnalyticsAsync` — получение аналитики
- `GetWordCloudAsync` — генерация облака слов

**DTO классы:**
- `SubmissionAnalysisDto` — результат загрузки работы
- `AnalysisReportDto` — детальный отчет
- `AssignmentAnalyticsDto` — аналитика по заданию
- `SubmissionReportDto` — информация о работе в аналитике
- `WordCloudDto` — URL облака слов

#### `Services/GatewayService.cs`

**Назначение:** Бизнес-логика координации микросервисов

**Основной метод: `SubmitWorkAsync`**

**Процесс обработки загрузки:**

1. **Загрузка файла:**
   - Вызов `FileStoringServiceClient.UploadFileAsync`
   - Получение `FileId`

2. **Проверка файла:**
   - Вызов `FileStoringServiceClient.GetFileMetadataAsync`
   - Подтверждение успешной загрузки

3. **Создание подачи:**
   - Вызов `FileStoringServiceClient.CreateSubmissionAsync`
   - Получение `SubmissionId`

4. **Запуск анализа:**
   - Вызов `FileAnalysisServiceClient.AnalyzeAsync`
   - Передача `SubmissionId`, `FileId`, `AssignmentId`

5. **Проверка отчета:**
   - Вызов `FileAnalysisServiceClient.GetReportBySubmissionIdAsync`
   - Подтверждение сохранения отчета

6. **Возврат результата:**
   - Формирование `SubmissionAnalysisDto`
   - Возврат клиенту

**Обработка ошибок:**
- Логирование всех ошибок
- Проброс исключений наверх для обработки в контроллере
- Retry-логика на уровне HTTP-клиентов

**Как работает:**
- Сервис координирует работу двух микросервисов
- Последовательно выполняет операции
- Агрегирует результаты в единый ответ
- Обрабатывает ошибки и логирует операции

#### `Services/IFileStoringServiceClient.cs`

**Назначение:** Интерфейс HTTP-клиента для File Storing Service

**Методы:**
- `UploadFileAsync` — загрузка файла
- `CreateSubmissionAsync` — создание подачи
- `GetFileContentAsync` — получение содержимого файла
- `GetSubmissionAsync` — получение подачи
- `GetFileMetadataAsync` — получение метаданных файла

**DTO классы:**
- `FileMetadataDto` — метаданные файла
- `SubmissionDto` — информация о подаче
- `FileContentDto` — содержимое файла

#### `Services/FileStoringServiceClient.cs`

**Назначение:** Реализация HTTP-клиента для File Storing Service

**Как работает:**
- Использует `HttpClient` для HTTP-запросов
- Сериализует/десериализует JSON через `System.Text.Json`
- Обрабатывает multipart/form-data для загрузки файлов
- Обрабатывает HTTP-ошибки и пробрасывает исключения
- Логирует все операции

**Особенности:**
- Retry-логика настроена на уровне `HttpClient` (через Polly)
- Таймаут: 30 секунд
- Обработка 400, 404, 500 статусов

#### `Services/IFileAnalysisServiceClient.cs`

**Назначение:** Интерфейс HTTP-клиента для File Analysis Service

**Методы:**
- `AnalyzeAsync` — запуск анализа
- `GetReportBySubmissionIdAsync` — получение отчета
- `GetAssignmentReportsAsync` — получение аналитики
- `GenerateWordCloudAsync` — генерация облака слов

**DTO классы:**
- `AnalysisReportResponseDto` — результат анализа
- `AssignmentAnalyticsDto` — аналитика по заданию
- `WordCloudDto` — URL облака слов

#### `Services/FileAnalysisServiceClient.cs`

**Назначение:** Реализация HTTP-клиента для File Analysis Service

**Как работает:**
- Аналогично `FileStoringServiceClient`
- Отправляет JSON-запросы
- Обрабатывает ответы и ошибки
- Логирует операции

---

### 📁 FileStoringService/

**Назначение:** Сервис хранения файлов и управления подачами

#### `FileStoringService.csproj`

**Назначение:** Файл проекта .NET

**Зависимости:**
- `Microsoft.AspNetCore.App`
- `Microsoft.EntityFrameworkCore.Sqlite` — SQLite для EF Core
- `Serilog.AspNetCore`
- `Swashbuckle.AspNetCore`

#### `Program.cs`

**Назначение:** Точка входа, настройка сервисов

**Основные функции:**

1. **Настройка Serilog:**
   - Логирование в консоль и файл (`logs/file-storing-.txt`)

2. **Настройка Entity Framework:**
   - SQLite база данных: `Data/filestore.db`
   - Автоматическое создание БД при запуске

3. **Настройка MVC и Swagger:**
   - Контроллеры
   - Swagger UI

4. **Настройка CORS:**
   - Политика "AllowAll"

5. **Health check:**
   - GET `/health`

6. **Инициализация БД:**
   - `db.Database.EnsureCreated()` — создание таблиц при первом запуске

**Как работает:**
- При запуске создается БД, если её нет
- Регистрируются сервисы через DI
- Запускается веб-сервер на порту 5001

#### `appsettings.json`

**Назначение:** Конфигурация приложения

**Содержимое:**
- Connection string для SQLite
- Настройки логирования

#### `Dockerfile`

**Назначение:** Инструкции для сборки Docker-образа

**Аналогично ApiGateway/Dockerfile, но:**
- Порт: 5001
- Точка входа: `dotnet FileStoringService.dll`

#### `Controllers/FilesController.cs`

**Назначение:** API для работы с файлами

**Endpoints:**

1. **POST `/api/files/upload`**
   - Загрузка файла (multipart/form-data)
   - Валидация: размер (макс. 50 MB), непустой файл
   - Возвращает: `FileMetadata`

2. **GET `/api/files/{fileId}/content`**
   - Получение содержимого файла
   - Возвращает: файл как `application/octet-stream`

3. **GET `/api/files/{fileId}/metadata`**
   - Получение метаданных файла
   - Возвращает: `FileMetadata`

**Обработка ошибок:**
- 400 Bad Request — ошибки валидации
- 404 Not Found — файл не найден
- 500 Internal Server Error — внутренняя ошибка

#### `Controllers/SubmissionsController.cs`

**Назначение:** API для работы с подачами

**Endpoints:**

1. **POST `/api/submissions`**
   - Создание подачи
   - Параметры: `studentName`, `assignmentId`, `fileId` (JSON)
   - Валидация: непустое имя, положительные ID
   - Возвращает: `Submission`

2. **GET `/api/submissions/{submissionId}`**
   - Получение подачи по ID
   - Возвращает: `Submission` с включенным `File`

3. **GET `/api/submissions/assignment/{assignmentId}`**
   - Получение всех подач по заданию
   - Возвращает: `List<Submission>`
   - Сортировка по `SubmittedAt`

**Обработка ошибок:**
- 400 Bad Request — ошибки валидации
- 404 Not Found — подача/файл не найден
- 500 Internal Server Error — внутренняя ошибка

#### `Services/IFileStoringService.cs`

**Назначение:** Интерфейс сервиса хранения

**Методы:**
- `UploadFileAsync` — загрузка файла
- `CreateSubmissionAsync` — создание подачи
- `GetFileContentAsync` — получение содержимого
- `GetFileMetadataAsync` — получение метаданных
- `GetSubmissionAsync` — получение подачи
- `GetAssignmentSubmissionsAsync` — получение подач по заданию
- `ComputeFileHashAsync` — вычисление хеша файла

#### `Services/FileStoringService.cs`

**Назначение:** Реализация бизнес-логики хранения

**Основные методы:**

1. **`UploadFileAsync`:**
   - Валидация файла (размер, имя)
   - Генерация уникального имени файла (GUID + оригинальное имя)
   - Сохранение файла в `uploads/`
   - Вычисление SHA256 хеша содержимого
   - Проверка на дубликаты (по хешу)
   - Сохранение метаданных в БД
   - Возврат `FileMetadata`

2. **`CreateSubmissionAsync`:**
   - Валидация входных данных
   - Проверка существования файла в БД
   - Проверка физического существования файла
   - Создание записи `Submission` в БД
   - Возврат `Submission`

3. **`GetFileContentAsync`:**
   - Получение метаданных из БД
   - Проверка физического существования файла
   - Чтение файла с диска
   - Возврат байтов

4. **`GetFileMetadataAsync`:**
   - Получение метаданных из БД по `FileId`
   - Возврат `FileMetadata`

5. **`GetSubmissionAsync`:**
   - Получение подачи из БД с включенным `File`
   - Возврат `Submission`

6. **`GetAssignmentSubmissionsAsync`:**
   - Получение всех подач по `AssignmentId`
   - Сортировка по `SubmittedAt`
   - Возврат `List<Submission>`

7. **`ComputeFileHashAsync`:**
   - Вычисление SHA256 хеша потока
   - Возврат хеша в hex-формате (lowercase)

**Обработка ошибок:**
- `ArgumentException` — ошибки валидации
- `KeyNotFoundException` — ресурс не найден
- `FileNotFoundException` — файл не найден на диске
- `DbUpdateException` — ошибки БД
- `IOException` — ошибки ввода-вывода

**Как работает:**
- Сервис работает с БД через Entity Framework
- Физические файлы хранятся в `uploads/`
- Метаданные хранятся в SQLite БД
- Все операции логируются

#### `Models/FileMetadata.cs`

**Назначение:** Модель метаданных файла

**Свойства:**
- `FileId` (int, PK) — уникальный идентификатор
- `FileName` (string) — оригинальное имя файла
- `FilePath` (string) — путь к файлу на диске
- `SizeBytes` (long) — размер файла в байтах
- `ContentHash` (string) — SHA256 хеш содержимого
- `UploadedAt` (DateTime) — время загрузки
- `Submissions` (ICollection<Submission>) — навигационное свойство

**Связи:**
- Один файл может иметь много подач (один-ко-многим)

#### `Models/Submission.cs`

**Назначение:** Модель подачи (загрузки работы студентом)

**Свойства:**
- `SubmissionId` (int, PK) — уникальный идентификатор
- `FileId` (int, FK) — ссылка на файл
- `StudentName` (string) — имя студента
- `AssignmentId` (int) — номер задания
- `SubmittedAt` (DateTime) — время подачи
- `File` (FileMetadata) — навигационное свойство

**Связи:**
- Много подач принадлежат одному файлу (многие-к-одному)

#### `Data/FileStoringContext.cs`

**Назначение:** Entity Framework контекст для работы с БД

**DbSets:**
- `Files` — таблица метаданных файлов
- `Submissions` — таблица подач

**Настройка модели:**

1. **FileMetadata:**
   - Primary Key: `FileId`
   - `FileName`: required, max length 500
   - `FilePath`: required, max length 1000
   - `ContentHash`: max length 64
   - Index на `UploadedAt`

2. **Submission:**
   - Primary Key: `SubmissionId`
   - `StudentName`: required, max length 500
   - `AssignmentId`: required
   - Foreign Key на `FileId` с каскадным удалением
   - Composite index на `(AssignmentId, SubmittedAt)`

**Как работает:**
- При первом запуске создаются таблицы
- Миграции не используются (только `EnsureCreated`)
- Контекст регистрируется в DI контейнере

---

### 📁 FileAnalysisService/

**Назначение:** Сервис анализа файлов на плагиат

#### `FileAnalysisService.csproj`

**Назначение:** Файл проекта .NET

**Зависимости:**
- `Microsoft.AspNetCore.App`
- `Microsoft.EntityFrameworkCore.Sqlite`
- `Serilog.AspNetCore`
- `Polly.Extensions.Http` — для HTTP-клиента к File Storing Service
- `Swashbuckle.AspNetCore`

#### `Program.cs`

**Назначение:** Точка входа, настройка сервисов

**Основные функции:**

1. **Настройка Serilog:**
   - Логирование в консоль и файл (`logs/file-analysis-.txt`)

2. **Настройка Entity Framework:**
   - SQLite база данных: `Data/analysis.db`
   - Автоматическое создание БД

3. **Настройка HTTP-клиента:**
   - HttpClient для File Storing Service
   - Retry-политика через Polly
   - Таймаут: 30 секунд

4. **Настройка сервисов:**
   - `IPlagiarismAnalyzer` → `PlagiarismAnalyzer`
   - `IAnalysisService` → `AnalysisService`
   - `IWordCloudService` → `WordCloudService`

5. **Настройка MVC и Swagger**

6. **Health check:**
   - GET `/health`

7. **Инициализация БД:**
   - `db.Database.EnsureCreated()`

**Как работает:**
- При запуске создается БД для хранения отчетов
- Регистрируются все сервисы через DI
- Запускается веб-сервер на порту 5002

#### `appsettings.json`

**Назначение:** Конфигурация приложения

**Содержимое:**
- Connection string для SQLite
- URL File Storing Service
- Настройки логирования

#### `Dockerfile`

**Назначение:** Инструкции для сборки Docker-образа

**Аналогично другим Dockerfile, но:**
- Порт: 5002
- Точка входа: `dotnet FileAnalysisService.dll`

#### `Controllers/AnalysisController.cs`

**Назначение:** API для анализа файлов

**Endpoints:**

1. **POST `/api/analysis/analyze`**
   - Запуск анализа подачи
   - Параметры: `submissionId`, `fileId`, `assignmentId` (JSON)
   - Возвращает: результат анализа

2. **GET `/api/analysis/report/{reportId}`**
   - Получение отчета по ID
   - Возвращает: `AnalysisReport`

3. **GET `/api/analysis/submission/{submissionId}/report`**
   - Получение отчета по SubmissionId
   - Возвращает: объект с результатами анализа

4. **GET `/api/analysis/assignment/{assignmentId}/reports`**
   - Получение всех отчетов по заданию
   - Возвращает: аналитику с информацией о студентах

5. **GET `/api/analysis/submission/{submissionId}/wordcloud`**
   - Генерация URL облака слов
   - Возвращает: объект с `wordCloudUrl`

**Обработка ошибок:**
- 400 Bad Request — ошибки валидации
- 404 Not Found — отчет/подача не найден
- 503 Service Unavailable — File Storing Service недоступен
- 500 Internal Server Error — внутренняя ошибка

#### `Services/IAnalysisService.cs`

**Назначение:** Интерфейс сервиса анализа

**Методы:**
- `AnalyzeSubmissionAsync` — анализ подачи
- `GetReportAsync` — получение отчета по ID
- `GetReportBySubmissionIdAsync` — получение отчета по SubmissionId
- `GetAssignmentReportsAsync` — получение отчетов по заданию

#### `Services/AnalysisService.cs`

**Назначение:** Реализация бизнес-логики анализа

**Основной метод: `AnalyzeSubmissionAsync`**

**Процесс анализа:**

1. **Создание отчета:**
   - Инициализация `AnalysisReport` со статусом "pending"

2. **Получение данных:**
   - Получение содержимого файла через `FileStoringServiceClient`
   - Получение всех подач по заданию
   - Получение информации о текущей подаче

3. **Подготовка данных для анализа:**
   - Для каждой подачи:
     - Получение содержимого файла
     - Извлечение текста
     - Вычисление N-грамм
     - Вычисление хеша
   - Создание списка `SubmissionInfo`

4. **Запуск анализа:**
   - Вызов `PlagiarismAnalyzer.AnalyzeAsync`
   - Получение результата анализа

5. **Сохранение отчета:**
   - Заполнение полей отчета
   - Создание записей `PlagiarismMatch` для совпадений
   - Сохранение в БД

6. **Возврат отчета**

**Вспомогательные методы:**

- `ComputeHash` — вычисление SHA256 хеша
- `ExtractText` — извлечение текста из байтов (UTF-8)
- `ComputeNgrams` — генерация 2-грамм из текста

**Обработка ошибок:**
- Логирование всех ошибок
- Сохранение отчета со статусом "error"
- Проброс исключений

**Как работает:**
- Сервис координирует процесс анализа
- Получает данные из File Storing Service
- Использует `PlagiarismAnalyzer` для анализа
- Сохраняет результаты в БД

#### `Services/IPlagiarismAnalyzer.cs`

**Назначение:** Интерфейс анализатора плагиата

**Методы:**
- `AnalyzeAsync` — анализ на плагиат

**Классы:**
- `PlagiarismAnalysisResult` — результат анализа
- `SubmissionInfo` — информация о подаче для анализа

#### `Services/PlagiarismAnalyzer.cs`

**Назначение:** Реализация алгоритма обнаружения плагиата

**Основной метод: `AnalyzeAsync`**

**Алгоритм анализа:**

1. **Извлечение текста:**
   - Декодирование байтов в UTF-8
   - Проверка на пустой текст

2. **Подготовка данных:**
   - Вычисление N-грамм текущего файла
   - Вычисление хеша текущего файла

3. **Фильтрация подач:**
   - Только более ранние подачи (по `SubmittedAt`)
   - Исключение текущей подачи

4. **Уровень 1: Проверка идентичного содержимого:**
   - Сравнение хешей
   - Если хеши совпадают → 100% плагиат

5. **Уровень 2: Алгоритм Жаккара:**
   - Для каждой более ранней подачи:
     - Вычисление коэффициента Жаккара между N-граммами
     - Поиск максимального сходства
   - Если сходство >= 70% → плагиат обнаружен

6. **Формирование результата:**
   - `PlagiarismDetected` — обнаружен ли плагиат
   - `PlagiarismScore` — процент сходства (0-100)
   - `MatchedSubmissionIds` — список ID совпавших подач

**Вспомогательные методы:**

- `ExtractText` — извлечение текста из байтов
- `ComputeHash` — вычисление SHA256 хеша текста
- `ComputeTextSignature` — генерация N-грамм из текста
- `ComputeJaccardSimilarity` — вычисление коэффициента Жаккара

**Параметры алгоритма:**
- Размер N-грамм: 2 (биграммы)
- Порог детектирования: 70%
- Хеш-алгоритм: SHA256

**Как работает:**
- Алгоритм выполняется асинхронно через `Task.Run`
- Нормализация текста (lowercase, удаление знаков препинания)
- Генерация биграмм из слов
- Вычисление коэффициента Жаккара между множествами N-грамм
- Логирование всех операций

#### `Services/IWordCloudService.cs`

**Назначение:** Интерфейс сервиса облака слов

**Методы:**
- `GenerateWordCloudUrlAsync` — генерация URL облака слов

#### `Services/WordCloudService.cs`

**Назначение:** Реализация генерации облака слов

**Основной метод: `GenerateWordCloudUrlAsync`**

**Процесс генерации:**

1. **Получение данных:**
   - Получение подачи через `FileStoringServiceClient`
   - Получение содержимого файла
   - Извлечение текста (UTF-8)

2. **Извлечение слов:**
   - Нормализация текста (lowercase)
   - Регулярное выражение для поиска слов
   - Фильтрация стоп-слов
   - Минимальная длина слова: 3 символа

3. **Подсчет частоты:**
   - Группировка слов
   - Подсчет частоты каждого слова
   - Сортировка по убыванию частоты
   - Взятие топ-50 слов

4. **Формирование данных для QuickChart:**
   - Создание JSON-конфигурации
   - Формат: Chart.js wordcloud

5. **Генерация URL:**
   - Кодирование данных в URL
   - Формирование URL: `https://quickchart.io/wordcloud?c={data}`

**Стоп-слова:**
- Английские: the, a, an, and, or, but, in, on, at, to, for, of, with, by, from, up, as, is, was, are, were, this, that, these, those, be, been, being, have, has, had, do, does, did, will, would, should, could
- Русские: и, в, на, с, к, по, за, из, что, это, то

**Как работает:**
- Сервис использует внешний API QuickChart.io
- Генерирует URL с параметрами облака слов
- Клиент открывает URL в браузере для просмотра

#### `Services/IFileStoringServiceClient.cs`

**Назначение:** Интерфейс HTTP-клиента для File Storing Service

**Методы:**
- `GetFileContentAsync` — получение содержимого файла
- `GetSubmissionAsync` — получение подачи
- `GetAssignmentSubmissionsAsync` — получение подач по заданию

**DTO классы:**
- `FileContentDto` — содержимое файла
- `SubmissionDto` — информация о подаче

#### `Services/FileStoringServiceClient.cs`

**Назначение:** Реализация HTTP-клиента для File Storing Service

**Как работает:**
- Использует `HttpClient` для запросов к File Storing Service
- Сериализует/десериализует JSON
- Обрабатывает ошибки
- Логирует операции

#### `Models/AnalysisReport.cs`

**Назначение:** Модель отчета анализа

**Свойства:**
- `ReportId` (int, PK) — уникальный идентификатор
- `SubmissionId` (int) — ID подачи
- `FileId` (int) — ID файла
- `AssignmentId` (int) — ID задания
- `PlagiarismScore` (int) — процент сходства (0-100)
- `PlagiarismDetected` (bool) — обнаружен ли плагиат
- `Status` (string) — статус анализа ("pending", "analyzed", "error")
- `ErrorMessage` (string) — сообщение об ошибке (если есть)
- `AnalysisTimestamp` (DateTime) — время анализа
- `Matches` (ICollection<PlagiarismMatch>) — навигационное свойство

**Связи:**
- Один отчет может иметь много совпадений (один-ко-многим)

#### `Models/PlagiarismMatch.cs`

**Назначение:** Модель совпадения плагиата

**Свойства:**
- `MatchId` (int, PK) — уникальный идентификатор
- `ReportId` (int, FK) — ссылка на отчет
- `MatchedSubmissionId` (int) — ID совпавшей подачи
- `SimilarityScore` (int) — процент сходства
- `Report` (AnalysisReport) — навигационное свойство

**Связи:**
- Много совпадений принадлежат одному отчету (многие-к-одному)

#### `Data/AnalysisContext.cs`

**Назначение:** Entity Framework контекст для работы с БД

**DbSets:**
- `Reports` — таблица отчетов
- `PlagiarismMatches` — таблица совпадений

**Настройка модели:**

1. **AnalysisReport:**
   - Primary Key: `ReportId`
   - `SubmissionId`, `FileId`, `AssignmentId`: required
   - `Status`: max length 50
   - Composite index на `(AssignmentId, AnalysisTimestamp)`
   - Index на `SubmissionId`

2. **PlagiarismMatch:**
   - Primary Key: `MatchId`
   - Foreign Key на `ReportId` с каскадным удалением

**Как работает:**
- При первом запуске создаются таблицы
- Контекст регистрируется в DI контейнере

---

## 🔄 Взаимодействие компонентов

### Поток обработки загрузки работы

```
Клиент
  │
  │ POST /api/gateway/submissions
  ▼
API Gateway (GatewayController)
  │
  │ SubmitWorkAsync()
  ▼
GatewayService
  │
  │ 1. UploadFileAsync()
  ├──► FileStoringServiceClient
  │      │
  │      │ POST /api/files/upload
  │      ▼
  │    File Storing Service (FilesController)
  │      │
  │      │ UploadFileAsync()
  │      ▼
  │    FileStoringService
  │      │
  │      │ Сохранение файла на диск
  │      │ Сохранение метаданных в БД
  │      │
  │      └──► FileMetadata (FileId)
  │
  │ 2. CreateSubmissionAsync()
  ├──► FileStoringServiceClient
  │      │
  │      │ POST /api/submissions
  │      ▼
  │    File Storing Service (SubmissionsController)
  │      │
  │      │ CreateSubmissionAsync()
  │      ▼
  │    FileStoringService
  │      │
  │      │ Создание записи Submission в БД
  │      │
  │      └──► Submission (SubmissionId)
  │
  │ 3. AnalyzeAsync()
  └──► FileAnalysisServiceClient
        │
        │ POST /api/analysis/analyze
        ▼
      File Analysis Service (AnalysisController)
        │
        │ AnalyzeSubmissionAsync()
        ▼
      AnalysisService
        │
        │ 1. GetFileContentAsync()
        ├──► FileStoringServiceClient
        │      │
        │      │ GET /api/files/{fileId}/content
        │      ▼
        │    File Storing Service
        │      │
        │      └──► FileContent (байты)
        │
        │ 2. GetAssignmentSubmissionsAsync()
        ├──► FileStoringServiceClient
        │      │
        │      │ GET /api/submissions/assignment/{id}
        │      ▼
        │    File Storing Service
        │      │
        │      └──► List<Submission>
        │
        │ 3. AnalyzeAsync()
        └──► PlagiarismAnalyzer
              │
              │ Анализ на плагиат
              │ - Проверка хешей
              │ - Алгоритм Жаккара
              │
              └──► PlagiarismAnalysisResult
                    │
                    │ Сохранение отчета в БД
                    ▼
                  AnalysisReport
```

### Поток получения аналитики

```
Клиент
  │
  │ GET /api/gateway/assignments/{id}/reports
  ▼
API Gateway (GatewayController)
  │
  │ GetAssignmentAnalyticsAsync()
  ▼
GatewayService
  │
  │ GetAssignmentReportsAsync()
  └──► FileAnalysisServiceClient
        │
        │ GET /api/analysis/assignment/{id}/reports
        ▼
      File Analysis Service (AnalysisController)
        │
        │ GetAssignmentReportsAsync()
        ▼
      AnalysisService
        │
        │ Получение отчетов из БД
        │
        │ GetSubmissionsForReports()
        └──► FileStoringServiceClient
              │
              │ GET /api/submissions/{id} (для каждого отчета)
              ▼
            File Storing Service
              │
              └──► Submission (для получения StudentName)
```

---

## 📊 Статистика проекта

### Количество файлов

- **C# файлы (.cs):** 29 файлов
- **Проектные файлы (.csproj):** 3 файла
- **Конфигурационные файлы (.json):** 4 файла
- **Docker файлы:** 4 файла (3 Dockerfile + 1 docker-compose.yml)
- **Документация:** 2 файла (README.md + PROJECT_STRUCTURE.md)
- **Прочие:** 1 файл (.gitignore, Postman коллекция)

**Итого: более 40 файлов**

### Распределение по сервисам

- **ApiGateway:** 10 файлов
- **FileStoringService:** 10 файлов
- **FileAnalysisService:** 14 файлов
- **Корневые файлы:** 5 файлов

---

## ✅ Соответствие требованиям

### Архитектурные требования

✅ **Микросервисная архитектура** — 3 независимых сервиса
✅ **API Gateway** — единая точка входа
✅ **Разделение ответственности** — каждый сервис имеет четкую область ответственности
✅ **Независимое развертывание** — каждый сервис в отдельном контейнере

### Функциональные требования

✅ **Загрузка файлов** — реализовано в File Storing Service
✅ **Обнаружение плагиата** — реализовано в File Analysis Service
✅ **Генерация отчетов** — реализовано в File Analysis Service
✅ **Аналитика по заданиям** — реализовано через API Gateway
✅ **Облако слов** — реализовано через QuickChart.io

### Технические требования

✅ **Контейнеризация** — Docker + Docker Compose
✅ **База данных** — SQLite для каждого сервиса
✅ **Логирование** — Serilog с записью в файлы
✅ **Обработка ошибок** — retry-логика через Polly
✅ **Health checks** — endpoint `/health` для каждого сервиса
✅ **API документация** — Swagger для всех сервисов

### Качество кода

✅ **Модульная структура** — разделение на контроллеры, сервисы, модели
✅ **Dependency Injection** — все зависимости через DI контейнер
✅ **Интерфейсы** — абстракция через интерфейсы
✅ **Обработка ошибок** — корректные HTTP-статусы и логирование
✅ **Валидация** — проверка входных данных

---

## 🎓 Заключение

Проект представляет собой полнофункциональную систему антиплагиата, построенную на микросервисной архитектуре. Все компоненты четко разделены по ответственности, код структурирован и документирован. Система готова к использованию и может быть легко расширена дополнительным функционалом.
