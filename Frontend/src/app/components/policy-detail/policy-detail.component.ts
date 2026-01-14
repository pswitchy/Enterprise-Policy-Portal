import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { PolicyService } from '../../services/policy.service';
import { Policy, PolicyStatus, PolicyType } from '../../models/policy';

@Component({
    selector: 'app-policy-detail',
    templateUrl: './policy-detail.component.html',
    styleUrls: ['./policy-detail.component.css']
})
export class PolicyDetailComponent implements OnInit {
    policyForm: FormGroup;
    isEditMode = false;
    policyId: number | null = null;
    policyTypes = Object.values(PolicyType);
    policyStatuses = Object.values(PolicyStatus);

    constructor(
        private fb: FormBuilder,
        private policyService: PolicyService,
        private route: ActivatedRoute,
        private router: Router
    ) {
        this.policyForm = this.fb.group({
            policyNumber: ['', Validators.required],
            type: [PolicyType.Auto, Validators.required],
            premiumAmount: [0, [Validators.required, Validators.min(0)]],
            startDate: ['', Validators.required],
            endDate: ['', Validators.required],
            status: [PolicyStatus.Pending, Validators.required],
            policyHolderId: [1, Validators.required] // Hardcoded for POC
        });
    }

    ngOnInit(): void {
        const id = this.route.snapshot.paramMap.get('id');
        if (id && id !== 'new') {
            this.isEditMode = true;
            this.policyId = +id;
            this.loadPolicy(this.policyId);
        }
    }

    loadPolicy(id: number): void {
        this.policyService.getPolicy(id).subscribe({
            next: (policy) => {
                this.policyForm.patchValue(policy);
            },
            error: (err) => console.error('Error loading policy', err)
        });
    }

    onSubmit(): void {
        if (this.policyForm.invalid) {
            return;
        }

        const policyData: Policy = { ...this.policyForm.value, id: this.policyId || 0 };

        if (this.isEditMode && this.policyId) {
            this.policyService.updatePolicy(this.policyId, policyData).subscribe({
                next: () => this.router.navigate(['/policies']),
                error: (err) => console.error('Error updating policy', err)
            });
        } else {
            this.policyService.createPolicy(policyData).subscribe({
                next: () => this.router.navigate(['/policies']),
                error: (err) => console.error('Error creating policy', err)
            });
        }
    }

    onCancel(): void {
        this.router.navigate(['/policies']);
    }
}
