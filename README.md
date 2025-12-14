# 🔍 Система антиплагиата - Микросервисная архитектура

## 📋 Оглавление

1. [Описание системы](#описание-системы)
2. [Архитектура](#архитектура)
3. [Технологический стек](#технологический-стек)
4. [Установка и запуск](#установка-и-запуск)
5. [Руководство по использованию](#руководство-по-использованию)
6. [API Документация](#api-документация)
7. [Алгоритм обнаружения плагиата](#алгоритм-обнаружения-плагиата)
8. [Решение проблем](#решение-проблем)

---

## 🎯 Описание системы

**Система антиплагиата** — это распределенное веб-приложение, построенное на микросервисной архитектуре, предназначенное для автоматической проверки студенческих работ на наличие заимствований (плагиата).

### Основные возможности

- ✅ **Загрузка файлов** — прием и сохранение студенческих работ
- ✅ **Автоматический анализ** — сравнение работ на наличие плагиата
- ✅ **Детектирование плагиата** — использование алгоритма Жаккара с N-граммами
- ✅ **Генерация отчетов** — создание детальных отчетов по каждой работе
- ✅ **Аналитика по заданиям** — статистика по всем работам в рамках задания
- ✅ **Облако слов** — визуализация ключевых слов из работы

### Сценарии использования

**Для преподавателей:**
- Проверка контрольных работ на списывание
- Анализ домашних заданий на оригинальность
- Получение статистики по заданию
- Просмотр детальных отчетов по каждой работе

**Для студентов:**
- Загрузка своих работ для проверки
- Получение информации о наличии плагиата

---

## 🏗️ Архитектура

Система построена на основе **микросервисной архитектуры** и состоит из трех независимых сервисов, координируемых через API Gateway.

### Компоненты системы

```
┌─────────────────────────────────────────────────────────────┐
│                      API Gateway (5000)                      │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  GatewayController                                    │   │
│  │  GatewayService                                      │   │
│  │  - Маршрутизация запросов                           │   │
│  │  - Координация сервисов                              │   │
│  │  - Агрегация данных                                  │   │
│  └──────────────────────────────────────────────────────┘   │
└──────────────┬──────────────────────────────┬─────────────────┘
               │                              │
               │                              │
    ┌──────────▼──────────┐      ┌───────────▼────────────┐
    │ File Storing        │      │ File Analysis          │
    │ Service (5001)      │      │ Service (5002)         │
    │                      │      │                        │
    │ - Хранение файлов    │      │ - Анализ на плагиат    │
    │ - Управление подачами│◄─────┤ - Генерация отчетов    │
    │ - SQLite БД          │      │ - Облако слов          │
    │                      │      │ - SQLite БД            │
    └──────────────────────┘      └────────────────────────┘
```

### 1. API Gateway (Порт 5000)

**Роль:** Единая точка входа в систему, маршрутизация и координация запросов.

**Основные функции:**
- Прием всех входящих HTTP-запросов от клиентов
- Маршрутизация запросов к соответствующим микросервисам
- Агрегация данных из нескольких сервисов
- Обработка ошибок и retry-логика через Polly
- Предоставление Swagger UI для тестирования API

**Зависимости:**
- File Storing Service (для работы с файлами и подачами)
- File Analysis Service (для анализа и отчетов)

**Основные компоненты:**
- `GatewayController` — обработка HTTP-запросов
- `GatewayService` — бизнес-логика координации сервисов
- `FileStoringServiceClient` — HTTP-клиент для File Storing Service
- `FileAnalysisServiceClient` — HTTP-клиент для File Analysis Service

### 2. File Storing Service (Порт 5001)

**Роль:** Хранение файлов и управление метаданными о подачах.

**Основные функции:**
- Загрузка и сохранение файлов на диск
- Вычисление SHA256 хеша содержимого файлов
- Создание и управление записями о подачах (submissions)
- Хранение метаданных файлов в SQLite БД
- Предоставление доступа к содержимому файлов

**База данных:**
- SQLite (`filestore.db`)
- Таблицы: `Files` (FileMetadata), `Submissions`

**Основные компоненты:**
- `FilesController` — API для работы с файлами
- `SubmissionsController` — API для работы с подачами
- `FileStoringService` — бизнес-логика хранения
- `FileStoringContext` — Entity Framework контекст

**Хранение файлов:**
- Физические файлы сохраняются в директории `uploads/`
- Имена файлов: `{GUID}_{original_filename}`
- Метаданные хранятся в БД

### 3. File Analysis Service (Порт 5002)

**Роль:** Анализ файлов на наличие плагиата и генерация отчетов.

**Основные функции:**
- Анализ текстового содержимого файлов
- Обнаружение плагиата с помощью алгоритма Жаккара
- Генерация отчетов о плагиате
- Создание облака слов через QuickChart.io
- Хранение результатов анализа в SQLite БД

**База данных:**
- SQLite (`analysis.db`)
- Таблицы: `Reports` (AnalysisReport), `PlagiarismMatches`

**Основные компоненты:**
- `AnalysisController` — API для анализа
- `AnalysisService` — координация процесса анализа
- `PlagiarismAnalyzer` — алгоритм обнаружения плагиата
- `WordCloudService` — генерация облака слов
- `AnalysisContext` — Entity Framework контекст

**Зависимости:**
- File Storing Service (для получения содержимого файлов)

### Взаимодействие сервисов

**Типичный поток обработки загрузки работы:**

1. **Клиент → API Gateway:** POST `/api/gateway/submissions` (файл + метаданные)
2. **API Gateway → File Storing Service:** POST `/api/files/upload` (загрузка файла)
3. **File Storing Service:** Сохранение файла, возврат FileId
4. **API Gateway → File Storing Service:** POST `/api/submissions` (создание подачи)
5. **File Storing Service:** Создание записи Submission, возврат SubmissionId
6. **API Gateway → File Analysis Service:** POST `/api/analysis/analyze` (запуск анализа)
7. **File Analysis Service → File Storing Service:** GET `/api/files/{fileId}/content` (получение содержимого)
8. **File Analysis Service → File Storing Service:** GET `/api/submissions/assignment/{id}` (получение всех подач)
9. **File Analysis Service:** Анализ на плагиат, сохранение отчета
10. **File Analysis Service → API Gateway:** Возврат результата анализа
11. **API Gateway → Клиент:** Возврат полного результата

---

## 🛠️ Технологический стек

### Backend
- **.NET 8.0** — платформа разработки
- **ASP.NET Core** — веб-фреймворк для REST API
- **Entity Framework Core** — ORM для работы с базами данных
- **SQLite** — легковесная база данных для каждого сервиса

### Инфраструктура
- **Docker** — контейнеризация приложений
- **Docker Compose** — оркестрация микросервисов
- **Polly** — библиотека для retry-логики и обработки ошибок

### Логирование и мониторинг
- **Serilog** — структурированное логирование
- **Health Checks** — проверка работоспособности сервисов

### Внешние сервисы
- **QuickChart.io** — генерация облака слов

### Документация
- **Swagger/OpenAPI** — автоматическая документация API

---

## 🚀 Установка и запуск

### Требования

- **Docker Desktop** (версия 20.10 или выше)
- **Windows 10/11** или **Linux/macOS**
- **4 GB RAM** (минимум)
- **5 GB свободного места** на диске

### Установка Docker Desktop

#### Windows

1. Скачайте Docker Desktop: https://www.docker.com/products/docker-desktop/
2. Установите программу, следуя инструкциям установщика
3. Запустите Docker Desktop и дождитесь полного запуска (иконка в трее должна быть зеленой)
4. Проверьте установку:
   ```powershell
   docker --version
   docker compose version
   ```

#### Linux/macOS

```bash
# Установка Docker (пример для Ubuntu)
sudo apt-get update
sudo apt-get install docker.io docker-compose
sudo systemctl start docker
sudo systemctl enable docker
```

### Запуск системы

#### Шаг 1: Откройте терминал в папке проекта

**Windows (PowerShell):**
```powershell
cd "C:\Users\aliba\OneDrive\Рабочий стол\KPO_3"
```

**Linux/macOS:**
```bash
cd /path/to/KPO_3
```

#### Шаг 2: Запустите систему

```bash
docker compose up --build
```

**Что происходит:**
- Docker скачивает базовые образы .NET 8.0 (при первом запуске)
- Собирает все три сервиса
- Создает Docker volumes для данных и логов
- Запускает все сервисы в правильном порядке (с учетом зависимостей)

**Время первого запуска:** 5-10 минут (зависит от скорости интернета)

#### Шаг 3: Дождитесь запуска

Ищите в выводе строки:
```
api-gateway          | info: Microsoft.Hosting.Lifetime[14]
api-gateway          |       Now listening on: http://[::]:5000
file-storing-service |       Now listening on: http://[::]:5001
file-analysis-service|       Now listening on: http://[::]:5002
```

Когда увидите эти строки — система запущена! ✅

### Проверка работоспособности

Откройте в браузере:
- **API Gateway Swagger:** http://localhost:5000/swagger
- **File Storing Service Swagger:** http://localhost:5001/swagger
- **File Analysis Service Swagger:** http://localhost:5002/swagger

**Health Checks:**
- http://localhost:5000/health
- http://localhost:5001/health
- http://localhost:5002/health

### Остановка системы

**Остановка (контейнеры остаются):**
```bash
docker compose stop
```

**Полная остановка и удаление контейнеров:**
```bash
docker compose down
```

**Остановка с удалением volumes (удалит все данные):**
```bash
docker compose down -v
```

### Просмотр логов

**Все логи:**
```bash
docker compose logs
```

**Логи конкретного сервиса:**
```bash
docker compose logs api-gateway
docker compose logs file-storing-service
docker compose logs file-analysis-service
```

**Логи в реальном времени:**
```bash
docker compose logs -f
```

---

## 📖 Руководство по использованию

### Быстрый старт

#### 1. Загрузка работы студента

**Через Swagger UI:**

1. Откройте http://localhost:5000/swagger
2. Найдите операцию `POST /api/gateway/submissions`
3. Нажмите "Try it out"
4. Заполните форму:
   - **studentName:** `Иван Иванов`
   - **assignmentId:** `1`
   - **file:** Выберите текстовый файл (`.txt`, `.cs`, `.py`, и т.д.)
5. Нажмите "Execute"

**Ответ:**
```json
{
  "submissionId": 1,
  "fileId": 1,
  "status": "analyzed",
  "plagiarismDetected": false,
  "plagiarismScore": 0
}
```

**Через cURL:**
```bash
curl -X POST "http://localhost:5000/api/gateway/submissions" \
  -F "studentName=Иван Иванов" \
  -F "assignmentId=1" \
  -F "file=@работа.txt"
```

#### 2. Получение отчета по работе

**Через Swagger:**
1. Операция `GET /api/gateway/submissions/{submissionId}/report`
2. Введите `submissionId: 1`
3. Нажмите "Execute"

**Ответ:**
```json
{
  "reportId": 1,
  "submissionId": 1,
  "plagiarismDetected": false,
  "plagiarismScore": 0,
  "matchedSubmissionIds": [],
  "analysisTimestamp": "2024-12-13T10:00:00Z"
}
```

#### 3. Получение аналитики по заданию

**Через Swagger:**
1. Операция `GET /api/gateway/assignments/{assignmentId}/reports`
2. Введите `assignmentId: 1`
3. Нажмите "Execute"

**Ответ:**
```json
{
  "assignmentId": 1,
  "totalSubmissions": 5,
  "plagiarismDetectedCount": 2,
  "reports": [
    {
      "submissionId": 1,
      "studentName": "Иван Иванов",
      "plagiarismDetected": false,
      "plagiarismScore": 0,
      "submittedAt": "2024-12-13T10:00:00Z"
    },
    {
      "submissionId": 2,
      "studentName": "Петр Петров",
      "plagiarismDetected": true,
      "plagiarismScore": 100,
      "submittedAt": "2024-12-13T10:05:00Z"
    }
  ]
}
```

#### 4. Генерация облака слов

**Через Swagger:**
1. Операция `GET /api/gateway/submissions/{submissionId}/wordcloud`
2. Введите `submissionId: 1`
3. Нажмите "Execute"

**Ответ:**
```json
{
  "submissionId": 1,
  "wordCloudUrl": "https://quickchart.io/wordcloud?c=..."
}
```

Скопируйте `wordCloudUrl` и откройте в браузере для просмотра облака слов.

### Примеры сценариев

#### Сценарий 1: Первая работа (плагиата нет)

1. Студент "Алиса" загружает работу по заданию №1
2. Система анализирует работу
3. Результат: `plagiarismDetected: false`, `plagiarismScore: 0`

#### Сценарий 2: Вторая работа (идентичная, плагиат обнаружен)

1. Студент "Боб" загружает **идентичный** файл по заданию №1
2. Система сравнивает с работой Алисы
3. Результат: `plagiarismDetected: true`, `plagiarismScore: 100`

#### Сценарий 3: Третья работа (частичное сходство)

1. Студент "Чарли" загружает работу, которая на 80% похожа на работу Алисы
2. Система вычисляет сходство по алгоритму Жаккара
3. Результат: `plagiarismDetected: true`, `plagiarismScore: 80`

#### Сценарий 4: Преподаватель проверяет все работы

1. Преподаватель запрашивает аналитику по заданию №1
2. Система возвращает список всех работ с результатами анализа
3. Преподаватель видит, у кого обнаружен плагиат

---

## 📚 API Документация

### API Gateway Endpoints

Все запросы должны отправляться на **API Gateway** (порт 5000).

#### POST /api/gateway/submissions

Загрузить работу студента на проверку.

**Request (multipart/form-data):**
- `studentName` (string, required) — имя студента
- `assignmentId` (int, required) — номер задания
- `file` (file, required) — файл работы (максимум 50 MB)

**Response 200:**
```json
{
  "submissionId": 1,
  "fileId": 1,
  "status": "analyzed",
  "plagiarismDetected": false,
  "plagiarismScore": 0
}
```

**Response 400:** Ошибка валидации (пустой файл, слишком большой файл, и т.д.)
**Response 503:** Один из микросервисов недоступен

#### GET /api/gateway/submissions/{submissionId}/report

Получить детальный отчет по работе.

**Parameters:**
- `submissionId` (int, path) — ID подачи

**Response 200:**
```json
{
  "reportId": 1,
  "submissionId": 1,
  "plagiarismDetected": false,
  "plagiarismScore": 0,
  "matchedSubmissionIds": [],
  "analysisTimestamp": "2024-12-13T10:00:00Z"
}
```

**Response 404:** Отчет не найден
**Response 503:** Сервис недоступен

#### GET /api/gateway/assignments/{assignmentId}/reports

Получить аналитику по всем работам задания.

**Parameters:**
- `assignmentId` (int, path) — ID задания

**Response 200:**
```json
{
  "assignmentId": 1,
  "totalSubmissions": 5,
  "plagiarismDetectedCount": 2,
  "reports": [
    {
      "submissionId": 1,
      "studentName": "Иван Иванов",
      "plagiarismDetected": false,
      "plagiarismScore": 0,
      "submittedAt": "2024-12-13T10:00:00Z"
    }
  ]
}
```

#### GET /api/gateway/submissions/{submissionId}/wordcloud

Получить URL облака слов для работы.

**Parameters:**
- `submissionId` (int, path) — ID подачи

**Response 200:**
```json
{
  "submissionId": 1,
  "wordCloudUrl": "https://quickchart.io/wordcloud?c=..."
}
```

**Response 404:** Подача не найдена

---

## 🔬 Алгоритм обнаружения плагиата

Система использует **многоуровневый подход** для обнаружения плагиата:

### Уровень 1: Проверка идентичного содержимого

- Вычисляется **SHA256 хеш** содержимого файла
- Хеш сравнивается с хешами всех ранее загруженных работ по тому же заданию
- Если хеши совпадают → **100% плагиат** (идентичные файлы)

**Преимущества:**
- Быстрое обнаружение полных копий
- Не зависит от форматирования

### Уровень 2: Временная последовательность

**Важно:** Система проверяет только **более ранние** работы!

- Если студент А сдал работу 1 января, а студент Б — 2 января
- Система сравнивает работу Б с работой А
- Более ранняя работа **НЕ может быть плагиатом** более поздней

**Логика:**
- Плагиат = копирование более ранней работы
- Первая работа всегда имеет `plagiarismScore: 0`

### Уровень 3: Алгоритм Жаккара с N-граммами

Если файлы не идентичны, используется алгоритм схожести:

#### Шаг 1: Нормализация текста
- Приведение к нижнему регистру
- Удаление знаков препинания
- Нормализация пробелов

#### Шаг 2: Генерация N-грамм
- Создаются **2-граммы (биграммы)** из последовательных слов
- Пример: "я написал программу" → ["я написал", "написал программу"]

#### Шаг 3: Вычисление коэффициента Жаккара

**Формула:**
```
J(A, B) = |A ∩ B| / |A ∪ B| * 100%
```

Где:
- `A` — множество N-грамм первой работы
- `B` — множество N-грамм второй работы
- `A ∩ B` — пересечение (общие N-граммы)
- `A ∪ B` — объединение (все уникальные N-граммы)

#### Шаг 4: Принятие решения

- **Порог детектирования:** 70%
- Если `J(A, B) >= 70%` → `plagiarismDetected: true`
- Если `J(A, B) < 70%` → `plagiarismDetected: false`

**Пример:**
- Работа А: "я написал программу на языке C#"
- Работа Б: "я написал программу на языке Python"
- Общие биграммы: "я написал", "написал программу", "программу на", "на языке"
- Сходство: ~60% → плагиат не обнаружен

### Параметры алгоритма

- **Размер N-грамм:** 2 (биграммы)
- **Порог детектирования:** 70%
- **Хеш-алгоритм:** SHA256

---

## 🐛 Решение проблем

### Проблема 1: Docker не запускается

**Симптомы:**
- Ошибка "Cannot connect to Docker daemon"
- Docker Desktop не запущен

**Решение:**
1. Запустите Docker Desktop
2. Дождитесь полного запуска (зеленая иконка в трее)
3. Проверьте: `docker ps`

### Проблема 2: Порты заняты

**Симптомы:**
- Ошибка "port is already allocated"
- Сервисы не запускаются

**Решение:**
1. Найдите процесс, использующий порт:
   ```powershell
   # Windows
   netstat -ano | findstr :5000
   
   # Linux/macOS
   lsof -i :5000
   ```
2. Остановите процесс или измените порты в `docker-compose.yml`

### Проблема 3: Swagger не открывается

**Симптомы:**
- Страница не загружается
- Ошибка "Connection refused"

**Решение:**
1. Проверьте, что контейнеры запущены:
   ```bash
   docker ps
   ```
   Должны быть видны 3 контейнера
2. Дождитесь полного запуска (1-2 минуты)
3. Проверьте логи:
   ```bash
   docker compose logs api-gateway
   ```

### Проблема 4: Файл не загружается

**Симптомы:**
- Ошибка при загрузке
- "File too large"

**Решение:**
1. Проверьте размер файла (максимум 50 MB)
2. Убедитесь, что файл — текстовый (`.txt`, `.cs`, `.py`, `.java`, и т.д.)
3. Проверьте формат файла

### Проблема 5: Плагиат не обнаруживается

**Симптомы:**
- Загрузили одинаковые файлы, но `plagiarismDetected = false`

**Решение:**
1. Убедитесь, что файлы действительно одинаковые
2. Проверьте, что `assignmentId` одинаковый для обеих работ
3. Убедитесь, что вторая работа загружена **ПОСЛЕ** первой
4. Проверьте логи:
   ```bash
   docker compose logs file-analysis-service
   ```

### Проблема 6: Сервисы не могут связаться друг с другом

**Симптомы:**
- Ошибки "Connection refused" в логах
- Сервисы не отвечают

**Решение:**
1. Проверьте, что все сервисы в одной сети:
   ```bash
   docker network ls
   docker network inspect kpo_3_plagiarism-net
   ```
2. Проверьте health checks:
   ```bash
   curl http://localhost:5000/health
   curl http://localhost:5001/health
   curl http://localhost:5002/health
   ```
3. Перезапустите систему:
   ```bash
   docker compose down
   docker compose up --build
   ```

---

## 📊 Структура данных

### FileMetadata (File Storing Service)

```csharp
{
  "fileId": 1,
  "fileName": "работа.txt",
  "filePath": "uploads/{guid}_работа.txt",
  "sizeBytes": 1024,
  "contentHash": "sha256...",
  "uploadedAt": "2024-12-13T10:00:00Z"
}
```

### Submission (File Storing Service)

```csharp
{
  "submissionId": 1,
  "fileId": 1,
  "studentName": "Иван Иванов",
  "assignmentId": 1,
  "submittedAt": "2024-12-13T10:00:00Z"
}
```

### AnalysisReport (File Analysis Service)

```csharp
{
  "reportId": 1,
  "submissionId": 1,
  "fileId": 1,
  "assignmentId": 1,
  "plagiarismDetected": false,
  "plagiarismScore": 0,
  "status": "analyzed",
  "analysisTimestamp": "2024-12-13T10:00:00Z",
  "matches": [
    {
      "matchId": 1,
      "matchedSubmissionId": 2,
      "similarityScore": 100
    }
  ]
}
```

---

## 🔒 Безопасность

### Текущие ограничения

- Нет аутентификации и авторизации
- Нет ограничений на размер файла (кроме 50 MB)
- Нет валидации типов файлов
- CORS настроен на "AllowAll"

### Рекомендации для production

- Добавить JWT-аутентификацию
- Ограничить типы файлов (только текстовые)
- Настроить CORS для конкретных доменов
- Добавить rate limiting
- Использовать HTTPS
- Добавить валидацию входных данных

---

## 📈 Производительность

### Ограничения

- **Максимальный размер файла:** 50 MB
- **Таймаут HTTP-запросов:** 30 секунд
- **Retry-политика:** 3 попытки с экспоненциальной задержкой

### Масштабирование

Система спроектирована для горизонтального масштабирования:
- Каждый сервис может быть запущен в нескольких экземплярах
- База данных SQLite — ограничение для масштабирования
- Рекомендуется миграция на PostgreSQL/MySQL для production

---

## 📝 Лицензия

Этот проект создан в учебных целях.

---

## 🤝 Поддержка

При возникновении проблем:

1. Проверьте логи: `docker compose logs`
2. Убедитесь, что все сервисы запущены: `docker ps`
3. Проверьте health checks
4. Перезапустите систему: `docker compose down && docker compose up --build`

---

**Удачи в использовании! 🚀**
