<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Run the migrations.
     */
    public function up(): void
    {
        Schema::create('prices', function (Blueprint $table) {
            $table->id();
            $table->foreignId("pass_id")->constrained("passes","id")->cascadeOnDelete();
            $table->enum("travel_class",["first","second"]);
            $table->enum("age_group",["adult","senior","youth","twin"]);
            $table->decimal("price");
            $table->timestamps();
            $table->unique(["pass_id","travel_class","age_group"]);
        });
    }

    /**
     * Reverse the migrations.
     */
    public function down(): void
    {
        Schema::dropIfExists('prices');
    }
};
