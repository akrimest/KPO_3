# KPO-3: Система анализа плагиата в микросервисной архитектуре

Проект реализует систему из трех микросервисов для загрузки, хранения и анализа файлов на плагиат с использованием метода Жаккара для сравнения документов.

## Компоненты системы

### FileStoringService (порт 5001)

Микросервис управления файлами и отправками студентов.

Эндпоинты:
- `POST /api/files/upload` - загрузка файла (multipart/form-data, до 50 МБ)
- `GET /api/files/{fileId}/content` - получение содержимого файла
- `GET /api/files/{fileId}/metadata` - получение метаданных файла
- `POST /api/submissions` - создание отправки (studentName, assignmentId, fileId)
- `GET /api/submissions/{submissionId}` - получение информации об отправке
- `GET /api/submissions/assignment/{assignmentId}` - все отправки по заданию

База: SQLite (`Data/file-storing.db`). Таблицы: Files, Submissions с FK и индексами.

### FileAnalysisService (порт 5002)

Микросервис анализа на плагиат. Использует алгоритм Жаккара на основе 2-грамм для сравнения текстов.

Эндпоинты:
- `POST /api/analysis/analyze` – запуск анализа отправки (submissionId, fileId, assignmentId)
- `GET /api/analysis/submission/{submissionId}/report` - отчет анализа по отправке
- `GET /api/analysis/assignment/{assignmentId}/reports` - отчеты по всем отправкам задания
- `GET /health` - проверка состояния

Логика: анализирует текущую отправку против всех предыдущих отправок по заданию, вычисляет процент схожести, флаг плагиата (>70%), сохраняет отчет в БД.

База: SQLite (`Data/analysis.db`). Таблицы: AnalysisReports, PlagiarismMatches.

### ApiGateway (порт 5000)

Единая точка входа для клиентов. Оркестрирует вызовы к FileStoringService и FileAnalysisService.

Эндпоинты:
`POST /api/gateway/submissions` – комплексная операция: upload файла, создание submission, анализ
`GET /api/gateway/submissions/{submissionId}/report` – отчет анализа
`GET /api/gateway/assignments/{assignmentId}/reports` – агрегированная аналитика по заданию
`GET /health` – проверка состояния

Функции: валидация входных данных, управление ошибками (4xx/5xx), логирование операций, retry-политика для inter-service вызовов.

## Запуск через Docker

Требования: Docker, Docker Compose; порты 5000–5002 свободны.

```bash
docker compose build
docker compose up
```

Swagger UI сервисов:
- Gateway: `http://localhost:5000/swagger`
- FileStoringService: `http://localhost:5001/swagger`
- FileAnalysisService: `http://localhost:5002/swagger`

## Сценарий проверки

1. Открыть Swagger Gateway: `http://localhost:5000/swagger`.
2. Вызвать `POST /api/gateway/submissions`:
   - `studentName` – имя студента;
   - `assignmentId` – ID задания;
   - `file` – текстовый файл.
3. Получить `submissionId` из ответа.
4. Вызвать `GET /api/gateway/submissions/{submissionId}/report`:
   - Проверить `plagiarismDetected` и `plagiarismScore`.
5. Для проверки аналитики по заданию:
   - `GET /api/gateway/assignments/{assignmentId}/reports` – показывает количество отправок, процент с плагиатом, детали каждой отправки.

Для чистой пересборки БД удалите файлы в `Data/` перед запуском.

# Конструирование программного обеспечения, БПИ243, Алибаева Алия