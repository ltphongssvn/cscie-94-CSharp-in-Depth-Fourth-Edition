#!/bin/bash

# Target date: January 26, 2026
target_date="2026-01-26"
target_timestamp=$(date -d "$target_date" +%s)

# Current date
current_date=$(date +%Y-%m-%d)
current_timestamp=$(date +%s)

# Calculate total days
total_days=$(( ($target_timestamp - $current_timestamp) / 86400 ))

echo "Creating $total_days branches from $current_date to $target_date"

# Loop through each day
for ((i=total_days; i>=1; i--)); do
    # Calculate the date for this iteration
    days_ahead=$((total_days - i))
    branch_date=$(date -d "$current_date + $days_ahead days" +%Y-%m-%d)
    
    # Format branch name
    month=$(date -d "$branch_date" +%b | tr '[:upper:]' '[:lower:]')
    day=$(date -d "$branch_date" +%d)
    
    branch_name="feature/${month}-${day}-${i}-days-to-CSCIE-94"
    
    echo "Creating branch: $branch_name (Date: $branch_date, Days remaining: $i)"
    git branch "$branch_name"
done

echo "All branches created successfully"
git branch | grep "feature/"
