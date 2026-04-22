# src-python — Backend (Python)

This folder contains lightweight Python backend services built with **Flask**.

---

## Folder Structure

```
src-python/
├── api/                             # Flask API starter
│   ├── app.py                       # Flask application
│   ├── requirements.txt             # Python dependencies
│   ├── .env.example                 # Configuration template
│   └── README.md                    # API-specific documentation
│
└── ui/                              # Python UI (Streamlit, etc.) (optional)
    └── README.md
```

---

## Prerequisites

| Tool | Minimum Version | Download |
|------|-----------------|----------|
| Python | 3.11+ | [https://www.python.org/downloads](https://www.python.org/downloads) |
| pip | 23+ | bundled with Python |

Verify installation:

```bash
python --version
pip --version
```

---

## Getting Started

### 1. Navigate to the API Directory

```bash
cd src-python/api
```

### 2. Create a Virtual Environment

```bash
# On macOS / Linux
python -m venv venv
source venv/bin/activate

# On Windows
python -m venv venv
venv\Scripts\activate
```

### 3. Install Dependencies

```bash
pip install -r requirements.txt
```

### 4. Configure Environment

```bash
cp .env.example .env

# Edit .env with your settings
```

### 5. Run the Application

```bash
python app.py

# The API will be available at http://localhost:5000
```

---

## Project Structure

### `app.py` — Flask Application

The main Flask application file. Contains:

- **Route Definitions** — HTTP endpoints mapping to functions
- **Error Handlers** — Custom error responses
- **Middleware Configuration** — Request/response processing
- **Application Factory** (optional for larger apps)

### `requirements.txt` — Dependencies

Lists all Python packages and versions:

```
flask==3.0.0
python-dotenv==1.0.0
gunicorn==21.2.0
```

Install or update dependencies:

```bash
pip install -r requirements.txt

# Or, after adding new packages:
pip freeze > requirements.txt
```

### `.env.example` — Configuration Template

Shows all required environment variables. Copy to `.env` for local development:

```bash
cp .env.example .env
```

Do NOT commit `.env` to source control.

---

## API Endpoints

### Health Check

```
GET /health

Response (200):
{
  "status": "healthy",
  "timestamp": "2024-04-22T10:30:45.123456"
}
```

### Example Endpoint

```
GET /api/example/{message}

Response (200):
{
  "success": true,
  "message": "Received: hello",
  "timestamp": "2024-04-22T10:30:45.123456"
}
```

---

## Adding New Endpoints

### 1. Define a Route

```python
from flask import jsonify

@app.route('/api/users/<int:user_id>', methods=['GET'])
def get_user(user_id: int):
    """Retrieve a user by ID."""
    # Your logic here
    return jsonify({
        'success': True,
        'data': {'id': user_id, 'name': 'John Doe'}
    }), 200
```

### 2. Handle Errors

```python
@app.route('/api/users/<int:user_id>', methods=['GET'])
def get_user(user_id: int):
    try:
        # Your logic
        if user_id < 1:
            raise ValueError('Invalid user ID')
        return jsonify({'success': True}), 200
    except ValueError as e:
        return jsonify({
            'success': False,
            'error': str(e)
        }), 400
```

### 3. Add JSON Request Body

```python
from flask import request

@app.route('/api/users', methods=['POST'])
def create_user():
    """Create a new user."""
    data = request.get_json()
    
    if not data or 'name' not in data:
        return jsonify({'error': 'Missing name'}), 400
    
    # Your logic here
    return jsonify({'success': True, 'id': 1}), 201
```

---

## Configuration

### Environment Variables

Edit `.env` to configure the application:

```env
FLASK_ENV=development
FLASK_DEBUG=True
API_HOST=0.0.0.0
API_PORT=5000
SECRET_KEY=your-secret-key-here
```

Access in code:

```python
import os
from dotenv import load_dotenv

load_dotenv()
secret_key = os.getenv('SECRET_KEY')
debug_mode = os.getenv('FLASK_DEBUG', False)
```

### Database (if applicable)

For data persistence, add a database library:

```bash
pip install flask-sqlalchemy
```

Then configure and use it:

```python
from flask_sqlalchemy import SQLAlchemy

app.config['SQLALCHEMY_DATABASE_URI'] = 'sqlite:///app.db'
db = SQLAlchemy(app)

class User(db.Model):
    id = db.Column(db.Integer, primary_key=True)
    name = db.Column(db.String(100), nullable=False)
```

---

## Running in Production

### Using Gunicorn

```bash
# Install (if not already)
pip install gunicorn

# Run
gunicorn -w 4 -b 0.0.0.0:8000 app:app
```

Options:
- `-w 4` — Number of worker processes
- `-b 0.0.0.0:8000` — Bind to all interfaces on port 8000
- `app:app` — Module and Flask app instance

### Using Docker

Create a `Dockerfile`:

```dockerfile
FROM python:3.11-slim

WORKDIR /app

COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt

COPY . .

CMD ["gunicorn", "-w", "4", "-b", "0.0.0.0:8000", "app:app"]
```

Build and run:

```bash
docker build -t company-projectname-api .
docker run -p 8000:8000 company-projectname-api
```

---

## Troubleshooting

### ModuleNotFoundError

Ensure the virtual environment is activated:

```bash
source venv/bin/activate  # macOS/Linux
# or
venv\Scripts\activate  # Windows
```

### Port Already in Use

Change the port in `app.py` or via environment variable:

```python
if __name__ == '__main__':
    port = int(os.getenv('API_PORT', 5000))
    app.run(host='0.0.0.0', port=port, debug=True)
```

### ImportError for Flask

Reinstall dependencies:

```bash
pip install -r requirements.txt
```

---

## Testing

Add a test file:

```python
# test_app.py
import unittest
from app import app

class TestApp(unittest.TestCase):
    def setUp(self):
        self.app = app.test_client()

    def test_health(self):
        response = self.app.get('/health')
        self.assertEqual(response.status_code, 200)

if __name__ == '__main__':
    unittest.main()
```

Run tests:

```bash
python -m unittest test_app.py
```

---

## Next Steps

1. Read the [main README](../README.md) for full project context
2. Add database models if needed
3. Implement business logic endpoints
4. Write unit tests
5. Connect to the React frontend via API calls
6. Deploy using Docker or your hosting platform

---

## Resources

- [Flask Documentation](https://flask.palletsprojects.com)
- [Flask-SQLAlchemy](https://flask-sqlalchemy.palletsprojects.com)
- [Gunicorn Documentation](https://gunicorn.org)
- [Python Virtual Environments](https://docs.python.org/3/tutorial/venv.html)
- [Docker Documentation](https://docs.docker.com)

---

**Ready to build?** Run `python app.py` and start coding! 🚀
