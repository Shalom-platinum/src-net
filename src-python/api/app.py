"""
Company ProjectName - Python Backend API
Template starter using Flask.

To run locally:
    python app.py

To use with production server:
    gunicorn -w 4 -b 0.0.0.0:8000 app:app
"""

from flask import Flask, jsonify
from datetime import datetime

app = Flask(__name__)


@app.route('/health', methods=['GET'])
def health():
    """Health check endpoint."""
    return jsonify({
        'status': 'healthy',
        'timestamp': datetime.utcnow().isoformat()
    }), 200


@app.route('/api/example/<string:message>', methods=['GET'])
def example(message: str):
    """
    Example API endpoint demonstrating the template structure.
    In a real application, replace this with your business logic.
    
    Args:
        message: A message string to echo back
        
    Returns:
        JSON response with the received message
    """
    return jsonify({
        'success': True,
        'message': f'Received: {message}',
        'timestamp': datetime.utcnow().isoformat()
    }), 200


@app.errorhandler(404)
def not_found(error):
    """Handle 404 errors."""
    return jsonify({
        'success': False,
        'error': 'Not Found',
        'message': 'The requested endpoint does not exist'
    }), 404


@app.errorhandler(500)
def server_error(error):
    """Handle 500 errors."""
    return jsonify({
        'success': False,
        'error': 'Internal Server Error',
        'message': 'An unexpected error occurred'
    }), 500


if __name__ == '__main__':
    app.run(debug=True, host='0.0.0.0', port=5000)
