import { Component, OnInit } from '@angular/core';
import { MatTableDataSource } from '@angular/material/table';
import { Policy, PolicyStatus, PolicyType } from '../../models/policy';
import { PolicyService } from '../../services/policy.service';

@Component({
    selector: 'app-policy-list',
    templateUrl: './policy-list.component.html',
    styleUrls: ['./policy-list.component.css']
})
export class PolicyListComponent implements OnInit {
    displayedColumns: string[] = ['policyNumber', 'type', 'premiumAmount', 'startDate', 'endDate', 'status', 'actions'];
    dataSource = new MatTableDataSource<Policy>([]);

    constructor(private policyService: PolicyService) { }

    ngOnInit(): void {
        this.loadPolicies();
    }

    loadPolicies(): void {
        this.policyService.getPolicies().subscribe({
            next: (data) => {
                this.dataSource.data = data;
            },
            error: (err) => {
                console.error('Error fetching policies', err);
            }
        });
    }

    deletePolicy(id: number): void {
        if (confirm('Are you sure you want to delete this policy?')) {
            this.policyService.deletePolicy(id).subscribe({
                next: () => {
                    this.loadPolicies();
                },
                error: (err) => console.error('Error deleting policy', err)
            });
        }
    }
}
