#!/bin/sh
set -e

echo "Waiting for LocalStack..."
until awslocal s3 ls >/dev/null 2>&1; do
  sleep 1
done

echo "Creating S3 bucket: ${S3_BUCKET}"
awslocal s3 mb s3://${S3_BUCKET} || true

echo "Creating SQS queues"
awslocal sqs create-queue --queue-name ${SQS_QUEUE_FILE_UPLOADED} || true
awslocal sqs create-queue --queue-name ${SQS_QUEUE_FILE_PROCESSED} || true

echo "Verifying SES identity: ${SES_EMAIL}"
awslocal ses verify-email-identity --email-address ${SES_EMAIL} || true

echo "LocalStack init complete"
