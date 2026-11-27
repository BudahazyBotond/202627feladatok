<?php

namespace App\Http\Requests;

use Illuminate\Contracts\Validation\ValidationRule;
use Illuminate\Foundation\Http\FormRequest;

class StoreTransactionRequest extends FormRequest
{
    /**
     * Determine if the user is authorized to make this request.
     */
    public function authorize(): bool
    {
        return true;
    }

    /**
     * Get the validation rules that apply to the request.
     *
     * @return array<string, ValidationRule|array<mixed>|string>
     */
    public function rules(): array
    {
        return [
            "note" => ["string","max:255"],
            "amount" => ["required","numeric","min:0"],
            "sender_account_id" => ["required","exists:accounts,id", "different:recipient_account_id"],
            "recipient_account_id" => ["required","exists:accounts,id", "different:sender_account_id"],        
        ];
    }
}
