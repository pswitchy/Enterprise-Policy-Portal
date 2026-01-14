import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Policy } from '../models/policy';

@Injectable({
    providedIn: 'root'
})
export class PolicyService {
    private apiUrl = '/api/policies';

    constructor(private http: HttpClient) { }

    getPolicies(): Observable<Policy[]> {
        return this.http.get<Policy[]>(this.apiUrl);
    }

    getPolicy(id: number): Observable<Policy> {
        return this.http.get<Policy>(`${this.apiUrl}/${id}`);
    }

    createPolicy(policy: Policy): Observable<Policy> {
        return this.http.post<Policy>(this.apiUrl, policy);
    }

    updatePolicy(id: number, policy: Policy): Observable<void> {
        return this.http.put<void>(`${this.apiUrl}/${id}`, policy);
    }

    deletePolicy(id: number): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/${id}`);
    }

    calculatePremium(policy: Partial<Policy>): Observable<number> {
        return this.http.post<number>(`${this.apiUrl}/calculate-premium`, policy);
    }
}
