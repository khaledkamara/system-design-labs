<?php

// The fake SMS provider for the tests: appends each message's text to the file in SMS_LOG.
file_put_contents(getenv('SMS_LOG'), file_get_contents('php://input') . "\n", FILE_APPEND);
http_response_code(200);
