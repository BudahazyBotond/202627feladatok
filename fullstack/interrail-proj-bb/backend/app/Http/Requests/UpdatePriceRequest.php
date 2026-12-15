<?php

namespace App\Http\Requests;

use Illuminate\Contracts\Validation\ValidationRule;
use Illuminate\Foundation\Http\FormRequest;

class UpdatePriceRequest extends FormRequest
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
            "pass_id" => ["required", "integer", "exists:passes,id"],
            "travel_class" => ["required", "string", "in:first,second"],
            "age_group" => ["required", "string", "in:adult,senior,youth,twin"],
            "price" => ["required", "numeric", "min:0"],
        ];
    }
}
